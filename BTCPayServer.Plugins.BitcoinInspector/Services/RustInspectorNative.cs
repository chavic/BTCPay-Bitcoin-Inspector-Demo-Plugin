using System;
using System.Runtime.InteropServices;

namespace BTCPayServer.Plugins.BitcoinInspector.Services;

internal static class RustInspectorNative
{
    private const string NativeLibrary = "bitcoin_inspector_native";
    private const string NullResponseErrorJson = "{\"ok\":false,\"error\":\"native library returned null\"}";

    [DllImport(NativeLibrary, EntryPoint = "rd_version", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr RdVersion();

    [DllImport(NativeLibrary, EntryPoint = "rd_inspect", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr RdInspect([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    [DllImport(NativeLibrary, EntryPoint = "rd_string_free", CallingConvention = CallingConvention.Cdecl)]
    private static extern void RdStringFree(IntPtr ptr);

    public static string GetVersion()
    {
        var ptr = RdVersion();
        return Marshal.PtrToStringUTF8(ptr) ?? "bitcoin-inspector-native unknown";
    }

    public static string Inspect(string input)
    {
        var ptr = RdInspect(input ?? string.Empty);
        if (ptr == IntPtr.Zero)
        {
            return NullResponseErrorJson;
        }

        try
        {
            return Marshal.PtrToStringUTF8(ptr) ?? NullResponseErrorJson;
        }
        finally
        {
            RdStringFree(ptr);
        }
    }
}
