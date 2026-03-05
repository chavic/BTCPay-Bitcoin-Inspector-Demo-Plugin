#![crate_name = "bitcoin_inspector_native"]

use bitcoin::address::NetworkUnchecked;
use bitcoin::{Address, AddressType, Network};
use serde::Serialize;
use std::ffi::{c_char, CStr, CString};
use std::fmt::Write;
use std::str::FromStr;
use url::form_urlencoded;

const VERSION_BYTES: &[u8] = concat!("bitcoin-inspector-native ", env!("CARGO_PKG_VERSION"), "\0").as_bytes();

#[derive(Serialize)]
struct InspectEnvelope {
    ok: bool,
    #[serde(skip_serializing_if = "Option::is_none")]
    error: Option<String>,
    #[serde(skip_serializing_if = "Option::is_none")]
    result: Option<InspectResult>,
}

#[derive(Serialize)]
struct InspectResult {
    input_kind: &'static str,
    address: String,
    network_guess: String,
    #[serde(skip_serializing_if = "Option::is_none")]
    address_type: Option<String>,
    script_pub_key: String,
    #[serde(skip_serializing_if = "Option::is_none")]
    bip21: Option<Bip21Fields>,
}

#[derive(Serialize)]
struct Bip21Fields {
    #[serde(skip_serializing_if = "Option::is_none")]
    amount: Option<String>,
    #[serde(skip_serializing_if = "Option::is_none")]
    label: Option<String>,
    #[serde(skip_serializing_if = "Option::is_none")]
    message: Option<String>,
    #[serde(skip_serializing_if = "Option::is_none")]
    pj: Option<String>,
    has_payjoin: bool,
}

#[no_mangle]
pub extern "C" fn rd_version() -> *const c_char { VERSION_BYTES.as_ptr() as *const c_char }

#[no_mangle]
pub unsafe extern "C" fn rd_inspect(input: *const c_char) -> *mut c_char {
    if input.is_null() {
        return string_to_ptr(error_json("input pointer is null"));
    }

    let input_str = match unsafe { CStr::from_ptr(input) }.to_str() {
        Ok(s) => s,
        Err(_) => return string_to_ptr(error_json("input is not valid UTF-8")),
    };

    let output = match inspect_input(input_str) {
        Ok(result) => InspectEnvelope { ok: true, error: None, result: Some(result) },
        Err(error) => InspectEnvelope { ok: false, error: Some(error), result: None },
    };

    let json = match serde_json::to_string(&output) {
        Ok(json) => json,
        Err(err) => error_json(&format!("failed to serialize result: {err}")),
    };

    string_to_ptr(json)
}

#[no_mangle]
pub unsafe extern "C" fn rd_string_free(ptr: *mut c_char) {
    if ptr.is_null() {
        return;
    }
    let _ = unsafe { CString::from_raw(ptr) };
}

fn inspect_input(input: &str) -> Result<InspectResult, String> {
    let trimmed = input.trim();
    if trimmed.is_empty() {
        return Err("input is empty".to_owned());
    }

    if trimmed.len() >= 8 && trimmed[..8].eq_ignore_ascii_case("bitcoin:") {
        inspect_bip21(trimmed)
    } else {
        let parsed = parse_address_details(trimmed)?;
        Ok(InspectResult {
            input_kind: "address",
            address: parsed.address,
            network_guess: parsed.network_guess,
            address_type: parsed.address_type,
            script_pub_key: parsed.script_pub_key,
            bip21: None,
        })
    }
}

struct AddressDetails {
    address: String,
    network_guess: String,
    address_type: Option<String>,
    script_pub_key: String,
}

fn parse_address_details(input: &str) -> Result<AddressDetails, String> {
    let parsed = Address::from_str(input).map_err(|e| format!("invalid bitcoin address: {e}"))?;
    let checked = parsed.clone().assume_checked();

    let network_guess = guess_network(&parsed);
    let address_type = checked.address_type().map(address_type_name);
    let script_pub_key = hex_encode(checked.script_pubkey().as_bytes());

    Ok(AddressDetails {
        address: checked.to_string(),
        network_guess,
        address_type,
        script_pub_key,
    })
}

fn inspect_bip21(input: &str) -> Result<InspectResult, String> {
    let payload = &input[8..];
    let (address_part, query_part) = match payload.split_once('?') {
        Some((addr, query)) => (addr.trim(), query),
        None => (payload.trim(), ""),
    };

    if address_part.is_empty() {
        return Err("bip21 URI is missing an address".to_owned());
    }

    let address = parse_address_details(address_part)?;
    let mut amount = None;
    let mut label = None;
    let mut message = None;
    let mut pj = None;

    for (key, value) in form_urlencoded::parse(query_part.as_bytes()) {
        match key.as_ref() {
            "amount" if amount.is_none() => amount = Some(value.into_owned()),
            "label" if label.is_none() => label = Some(value.into_owned()),
            "message" if message.is_none() => message = Some(value.into_owned()),
            "pj" if pj.is_none() => pj = Some(value.into_owned()),
            _ => {}
        }
    }

    let has_payjoin = pj.is_some();
    let bip21 = Bip21Fields { amount, label, message, pj, has_payjoin };

    Ok(InspectResult {
        input_kind: "bip21",
        address: address.address,
        network_guess: address.network_guess,
        address_type: address.address_type,
        script_pub_key: address.script_pub_key,
        bip21: Some(bip21),
    })
}

fn guess_network(address: &Address<NetworkUnchecked>) -> String {
    let mainnet = address.is_valid_for_network(Network::Bitcoin);
    let testnet_family = address.is_valid_for_network(Network::Testnet)
        || address.is_valid_for_network(Network::Signet)
        || address.is_valid_for_network(Network::Regtest);

    match (mainnet, testnet_family) {
        (true, false) => "mainnet".to_owned(),
        (false, true) => "testnet".to_owned(),
        (true, true) => "ambiguous".to_owned(),
        (false, false) => "unknown".to_owned(),
    }
}

fn address_type_name(address_type: AddressType) -> String {
    match address_type {
        AddressType::P2pkh => "p2pkh",
        AddressType::P2sh => "p2sh",
        AddressType::P2wpkh => "p2wpkh",
        AddressType::P2wsh => "p2wsh",
        AddressType::P2tr => "p2tr",
        _ => "unknown",
    }
    .to_owned()
}

fn hex_encode(bytes: &[u8]) -> String {
    let mut out = String::with_capacity(bytes.len() * 2);
    for b in bytes {
        let _ = write!(&mut out, "{b:02x}");
    }
    out
}

fn error_json(message: &str) -> String {
    serde_json::json!({
        "ok": false,
        "error": message,
    })
    .to_string()
}

fn string_to_ptr(value: String) -> *mut c_char {
    match CString::new(value) {
        Ok(value) => value.into_raw(),
        Err(_) => CString::new(r#"{"ok":false,"error":"response contains interior NUL byte"}"#)
            .expect("hardcoded JSON error should always be valid CString")
            .into_raw(),
    }
}

#[uniffi::export]
pub fn rust_core_version() -> String {
    format!("bitcoin-inspector-native {}", env!("CARGO_PKG_VERSION"))
}

#[uniffi::export]
pub fn describe_raw_tx(tx_hex: String) -> String {
    let clean = tx_hex.trim();
    if clean.is_empty() {
        return "empty transaction hex".to_owned();
    }

    let preview: String = clean.chars().take(16).collect();
    let suffix = if clean.len() > 16 { "..." } else { "" };
    format!("bytes={} preview={}{}", clean.len() / 2, preview, suffix)
}

#[uniffi::export]
pub async fn describe_raw_tx_async(tx_hex: String, delay_ms: u16) -> String {
    let delay = std::time::Duration::from_millis(delay_ms.into());
    if !delay.is_zero() {
        std::thread::sleep(delay);
    }
    describe_raw_tx(tx_hex)
}

uniffi::setup_scaffolding!("bitcoin_inspector_native");
