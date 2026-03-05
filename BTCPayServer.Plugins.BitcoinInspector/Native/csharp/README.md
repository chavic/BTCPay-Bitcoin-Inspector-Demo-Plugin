# Native C# bindings

This folder contains UniFFI-generated C# bindings for the plugin native Rust crate.

The plugin itself uses direct P/Invoke calls to `rd_version`, `rd_inspect`, and `rd_string_free`.

## Generate bindings

From this directory:

```bash
bash ./scripts/generate_bindings.sh
```

Or on Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\generate_bindings.ps1
```

Generation builds the Rust library, writes C# sources to `src/`, and copies native artifacts to `lib/`.

The Rust crate is configured to use your local generator at:

`/home/victor/Workspace/_Uniffi/uniffi-bindgen-cs/bindgen`

## Run Interop Tests

After generating bindings:

```bash
dotnet test NativeBindings.Tests.csproj
```
