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

## What It Does

The plugin takes a user input string from the BTCPay admin UI and returns a normalized JSON result from Rust.

- If input is a Bitcoin address, it reports network guess, address type, and scriptPubKey.
- If input is a BIP21 URI, it also reports `amount`, `label`, `message`, and `pj` (payjoin URL) when present.
- If parsing fails, it returns a structured error payload.

Example (address input):

```json
{
  "ok": true,
  "result": {
    "input_kind": "address",
    "address": "1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa",
    "network_guess": "mainnet",
    "address_type": "p2pkh",
    "script_pub_key": "76a914...88ac"
  }
}
```

Example (BIP21 input with payjoin):

```json
{
  "ok": true,
  "result": {
    "input_kind": "bip21",
    "address": "1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa",
    "network_guess": "mainnet",
    "address_type": "p2pkh",
    "script_pub_key": "76a914...88ac",
    "bip21": {
      "amount": "0.001",
      "label": "Demo",
      "message": "Hello",
      "pj": "https://example.com/pj",
      "has_payjoin": true
    }
  }
}
```

Example (invalid input):

```json
{
  "ok": false,
  "error": "invalid bitcoin address: ..."
}
```

## Native Rust Core (UniFFI + C#)

This project is wired to keep plugin core logic in Rust under:

`BTCPayServer.Plugins.BitcoinInspector/Native`

Generate C# bindings and native artifacts with:

```bash
bash BTCPayServer.Plugins.BitcoinInspector/Native/csharp/scripts/generate_bindings.sh
```

`dotnet build BTCPayServer.Plugins.BitcoinInspector/BTCPayServer.Plugins.BitcoinInspector.csproj`
also runs this automatically when native inputs change.

The setup uses the GitHub C# generator dependency:

`https://github.com/chavic/uniffi-bindgen-cs` (branch `chavic/uniffi-0-30-csharp-gap-fixes`)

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

## Local Setup and Test

These steps run from the repository root and support Linux + macOS.

1. Install required tooling:
   - Linux:
     - Docker + Docker Compose
     - .NET 8 SDK/runtime (`dotnet-sdk-8.0`, `dotnet-runtime-8.0`, `aspnet-runtime-8.0`)
     - Rust toolchain (`cargo`, `rustc`)
   - macOS (MacBook):
     - Xcode Command Line Tools: `xcode-select --install`
     - Homebrew
     - .NET 8 SDK/runtime: `brew install dotnet@8`
     - Rust toolchain: `brew install rustup-init && rustup-init -y`
     - Docker Desktop (or an equivalent Docker engine with Compose)

2. Ensure submodules are present:

```bash
git submodule update --init --recursive
```

3. Start BTCPay dev dependencies:

```bash
cd btcpayserver/BTCPayServer.Tests
docker compose up -d dev
cd ../..
```

4. Build plugin (auto-generates native bindings/artifacts when needed):

```bash
dotnet build BTCPayServer.Plugins.BitcoinInspector/BTCPayServer.Plugins.BitcoinInspector.csproj -c Debug
```

Manual fallback (explicit native generation):

```bash
bash BTCPayServer.Plugins.BitcoinInspector/Native/csharp/scripts/generate_bindings.sh
dotnet build BTCPayServer.Plugins.BitcoinInspector/BTCPayServer.Plugins.BitcoinInspector.csproj -c Debug -p:BitcoinInspectorAutoGenerateNativeBindings=false
```

5. Install plugin into BTCPay local plugin folder:

```bash
LIB_NAME=libbitcoin_inspector_native.so
if [ "$(uname -s)" = "Darwin" ]; then LIB_NAME=libbitcoin_inspector_native.dylib; fi

mkdir -p ~/.btcpayserver/Plugins/BTCPayServer.Plugins.BitcoinInspector
cp BTCPayServer.Plugins.BitcoinInspector/bin/Debug/net8.0/BTCPayServer.Plugins.BitcoinInspector.dll \
  ~/.btcpayserver/Plugins/BTCPayServer.Plugins.BitcoinInspector/
cp BTCPayServer.Plugins.BitcoinInspector/bin/Debug/net8.0/BTCPayServer.Plugins.BitcoinInspector.deps.json \
  ~/.btcpayserver/Plugins/BTCPayServer.Plugins.BitcoinInspector/
cp BTCPayServer.Plugins.BitcoinInspector/bin/Debug/net8.0/$LIB_NAME \
  ~/.btcpayserver/Plugins/BTCPayServer.Plugins.BitcoinInspector/
```

6. Run BTCPay:

```bash
cd btcpayserver
dotnet run --project BTCPayServer/BTCPayServer.csproj --launch-profile Bitcoin
```

7. Open UI and test:
   - Visit `http://localhost:14142`
   - Register the first admin user (if needed)
   - Open `http://localhost:14142/plugins/rustinspector`
   - Try an address input: `1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa`
   - Try a BIP21 input: `bitcoin:1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa?amount=0.001&label=Demo&message=Hello&pj=https%3A%2F%2Fexample.com%2Fpj`
