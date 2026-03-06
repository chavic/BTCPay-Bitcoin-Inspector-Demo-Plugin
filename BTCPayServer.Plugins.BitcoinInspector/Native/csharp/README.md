# Native C# bindings

This folder contains UniFFI-generated C# bindings for the plugin native Rust crate.

The plugin runtime path uses these UniFFI-generated bindings for native interop.

## Generate bindings

The plugin project build now auto-generates bindings/native artifacts when inputs change:

```bash
dotnet build ../../BTCPayServer.Plugins.BitcoinInspector.csproj -c Debug
```

You can disable auto-generation with:

```bash
dotnet build ../../BTCPayServer.Plugins.BitcoinInspector.csproj -c Debug -p:BitcoinInspectorAutoGenerateNativeBindings=false
```

Manual fallback:

From this directory:

```bash
bash ./scripts/generate_bindings.sh
```

Or on Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\generate_bindings.ps1
```

Generation builds the Rust library, writes C# sources to `src/`, and copies native artifacts to `lib/`.

The Rust crate is configured to use the GitHub generator dependency:

`https://github.com/chavic/uniffi-bindgen-cs` (branch `chavic/uniffi-0-30-csharp-gap-fixes`)

## Run Interop Tests

After generating bindings:

```bash
dotnet test NativeBindings.Tests.csproj
```
