# BTCPay Server Bitcoin Inspector

Bitcoin Inspector plugin for [BTCPay Server](https://github.com/btcpayserver).

Learn more in our [plugin documentation](https://docs.btcpayserver.org/Development/Plugins/).

## Purpose

This plugin is intentionally a small demo that proves the full integration path:

- BTCPay Server loads a plugin with a native Rust `.so` inside Linux
- C# calls into Rust and gets structured JSON back
- Rust owns response string allocation and C# frees it safely
- Errors are returned as JSON (`{ "ok": false, "error": "..." }`)

It is designed as a "minimum useful vertical slice" before adding larger Bitcoin features.

## Native Rust Core (UniFFI + C#)

This project is wired to keep plugin core logic in Rust under:

`BTCPayServer.Plugins.BitcoinInspector/Native`

Generate C# bindings and native artifacts with:

```bash
bash BTCPayServer.Plugins.BitcoinInspector/Native/csharp/scripts/generate_bindings.sh
```

The setup uses the local C# generator at:

`/home/victor/Workspace/_Uniffi/uniffi-bindgen-cs/bindgen`

Main inspection endpoint:

`GET /plugins/rustinspector/inspect?input=...`

## Current Input Support (v1 demo)

Accepted:

- Bitcoin addresses (Base58 and Bech32 families)
- BIP21 URIs (`bitcoin:...`)

Returned JSON includes:

- `network_guess` (mainnet/testnet family/ambiguous/unknown)
- `address_type` (`p2wpkh`, `p2tr`, `p2sh`, etc. when derivable)
- `script_pub_key` (hex)
- BIP21 fields when present: `amount`, `label`, `message`, `pj`, `has_payjoin`

Not supported yet:

- txid lookup
- raw transaction decode in the BTCPay UI endpoint
- PSBT parsing

## UI Path

- Page: `GET /plugins/rustinspector`
- JSON endpoint: `GET /plugins/rustinspector/inspect?input=...`

The page requires an authenticated BTCPay server-admin user (`CanModifyServerSettings`).
