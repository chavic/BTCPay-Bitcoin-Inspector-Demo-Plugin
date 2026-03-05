# BTCPay Server Bitcoin Inspector

Bitcoin Inspector plugin for [BTCPay Server](https://github.com/btcpayserver).

Learn more in our [plugin documentation](https://docs.btcpayserver.org/Development/Plugins/).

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
