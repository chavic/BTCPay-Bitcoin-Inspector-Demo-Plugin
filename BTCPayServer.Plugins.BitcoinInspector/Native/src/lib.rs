#![crate_name = "bitcoin_inspector_native"]

fn summarize_tx_hex(input: &str) -> String {
    let clean = input.trim();
    if clean.is_empty() {
        return "empty transaction hex".to_owned();
    }

    let preview: String = clean.chars().take(16).collect();
    let suffix = if clean.len() > 16 { "..." } else { "" };
    format!("bytes={} preview={}{}", clean.len() / 2, preview, suffix)
}

#[uniffi::export]
pub fn rust_core_version() -> String {
    format!("bitcoin-inspector-native {}", env!("CARGO_PKG_VERSION"))
}

#[uniffi::export]
pub fn describe_raw_tx(tx_hex: String) -> String {
    summarize_tx_hex(&tx_hex)
}

#[uniffi::export]
pub async fn describe_raw_tx_async(tx_hex: String, delay_ms: u16) -> String {
    let delay = std::time::Duration::from_millis(delay_ms.into());
    if !delay.is_zero() {
        std::thread::sleep(delay);
    }
    summarize_tx_hex(&tx_hex)
}

uniffi::setup_scaffolding!("bitcoin_inspector_native");
