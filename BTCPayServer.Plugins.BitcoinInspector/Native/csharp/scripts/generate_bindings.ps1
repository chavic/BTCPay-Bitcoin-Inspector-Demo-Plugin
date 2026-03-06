$ErrorActionPreference = "Stop"
$PSNativeCommandUseErrorActionPreference = $true

function Invoke-Native {
    param(
        [Parameter(Mandatory = $true)]
        [string] $Tool,
        [Parameter(ValueFromRemainingArguments = $true)]
        [string[]] $Args
    )

    & $Tool @Args
    if ($LASTEXITCODE -ne 0) {
        throw "Command failed ($LASTEXITCODE): $Tool $($Args -join ' ')"
    }
}

$osDescription = [System.Runtime.InteropServices.RuntimeInformation]::OSDescription
Write-Host "Running on $osDescription"

$isWindowsPlatform = [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::Windows)
$isMacPlatform = [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::OSX)
$isLinuxPlatform = [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::Linux)

if ($isWindowsPlatform) {
    $libName = "bitcoin_inspector_native.dll"
} elseif ($isMacPlatform) {
    $libName = "libbitcoin_inspector_native.dylib"
} elseif ($isLinuxPlatform) {
    $libName = "libbitcoin_inspector_native.so"
} else {
    throw "Unsupported OS: $osDescription"
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$nativeDir = Resolve-Path (Join-Path $scriptDir "..\..")
Set-Location $nativeDir

$cargoToml = Get-Content "Cargo.toml" -Raw
if ($cargoToml -notmatch 'uniffi-bindgen-cs\s*=\s*\{[^}]*git\s*=\s*"https://github.com/chavic/uniffi-bindgen-cs\.git"[^}]*branch\s*=\s*"chavic/uniffi-0-30-csharp-gap-fixes"') {
    throw "Cargo.toml must pin uniffi-bindgen-cs to https://github.com/chavic/uniffi-bindgen-cs.git branch chavic/uniffi-0-30-csharp-gap-fixes"
}

Write-Host "Building native core..."
Invoke-Native cargo build --features csharp --profile dev -j2

Write-Host "Cleaning csharp/src/ directory..."
New-Item -ItemType Directory -Force -Path "csharp/src" | Out-Null
Get-ChildItem "csharp/src" -Filter "*.cs" -ErrorAction SilentlyContinue | Remove-Item -Force

$previousUniffiLanguage = $env:UNIFFI_BINDGEN_LANGUAGE
$env:UNIFFI_BINDGEN_LANGUAGE = "csharp"
try {
    Write-Host "Generating C# bindings..."
    Invoke-Native cargo run --features csharp --profile dev --bin uniffi-bindgen '--' --library "target/debug/$libName" --out-dir "csharp/src/" --no-format
}
finally {
    if ($null -eq $previousUniffiLanguage) {
        Remove-Item Env:UNIFFI_BINDGEN_LANGUAGE -ErrorAction SilentlyContinue
    } else {
        $env:UNIFFI_BINDGEN_LANGUAGE = $previousUniffiLanguage
    }
}

Write-Host "Copying native library..."
New-Item -ItemType Directory -Force -Path "csharp/lib" | Out-Null
Copy-Item "target/debug/$libName" "csharp/lib/$libName" -Force

Write-Host "All done!"
