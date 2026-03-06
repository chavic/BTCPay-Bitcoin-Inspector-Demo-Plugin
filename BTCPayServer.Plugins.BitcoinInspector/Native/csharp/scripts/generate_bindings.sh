#!/usr/bin/env bash
set -euo pipefail

OS=$(uname -s)
echo "Running on $OS"

if [[ $OS == "Darwin" ]]; then
    LIBNAME=libbitcoin_inspector_native.dylib
elif [[ $OS == "Linux" ]]; then
    LIBNAME=libbitcoin_inspector_native.so
elif [[ $OS == MINGW* || $OS == MSYS* || $OS == CYGWIN* ]]; then
    LIBNAME=bitcoin_inspector_native.dll
else
    echo "Unsupported os: $OS"
    exit 1
fi

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR/../.."

if ! grep -Eq 'uniffi-bindgen-cs\s*=\s*\{[^}]*git\s*=\s*"https://github.com/chavic/uniffi-bindgen-cs\.git"[^}]*branch\s*=\s*"chavic/uniffi-0-30-csharp-gap-fixes"' Cargo.toml; then
    echo "Cargo.toml must pin uniffi-bindgen-cs to https://github.com/chavic/uniffi-bindgen-cs.git branch chavic/uniffi-0-30-csharp-gap-fixes"
    exit 1
fi

echo "Building native core..."
cargo build --features csharp --profile dev -j2

echo "Cleaning csharp/src/ directory..."
mkdir -p csharp/src
rm -f csharp/src/*.cs

echo "Generating C# bindings..."
UNIFFI_BINDGEN_LANGUAGE=csharp cargo run --features csharp --profile dev --bin uniffi-bindgen -- \
    --library target/debug/$LIBNAME \
    --out-dir csharp/src/ \
    --no-format

echo "Copying native library..."
mkdir -p csharp/lib
cp target/debug/$LIBNAME csharp/lib/$LIBNAME

echo "All done!"
