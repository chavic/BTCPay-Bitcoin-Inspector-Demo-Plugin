fn main() {
    uniffi_bindgen();
}

fn uniffi_bindgen() {
    // Parse command line arguments first so external language plugins can be selected.
    let args: Vec<String> = std::env::args().collect();
    let language = args
        .iter()
        .position(|arg| arg == "--language")
        .and_then(|idx| args.get(idx + 1).cloned())
        .or_else(|| std::env::var("UNIFFI_BINDGEN_LANGUAGE").ok());

    match language.as_deref() {
        #[cfg(feature = "csharp")]
        Some("csharp") => {
            uniffi_bindgen_cs::main().expect("Failed to generate csharp bindings");
        }
        _ => uniffi::uniffi_bindgen_main(),
    }
}
