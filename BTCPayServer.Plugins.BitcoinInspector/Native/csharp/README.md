# Native C# bindings

This folder contains UniFFI-generated C# bindings for the plugin native Rust crate.

The plugin runtime path uses these UniFFI-generated bindings for native interop.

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

The Rust crate is configured to use the GitHub generator dependency:

`https://github.com/chavic/uniffi-bindgen-cs` (branch `chavic/uniffi-0-30-csharp-gap-fixes`)

## Run Interop Tests

After generating bindings:

```bash
dotnet test NativeBindings.Tests.csproj
```
