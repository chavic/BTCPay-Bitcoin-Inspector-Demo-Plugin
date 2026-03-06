using System;
using System.Threading.Tasks;

namespace BTCPayServer.Plugins.BitcoinInspector.Services;

internal static class RustInspectorNative
{
    public static string GetVersion()
    {
        try
        {
            return BTCPayServer.Plugins.BitcoinInspector.Native.BitcoinInspectorNative.RustCoreVersion();
        }
        catch
        {
            return "bitcoin-inspector-native unknown";
        }
    }

    public static string Inspect(string input)
    {
        try
        {
            return BTCPayServer.Plugins.BitcoinInspector.Native.BitcoinInspectorNative.Inspect(input ?? string.Empty);
        }
        catch (Exception ex)
        {
            return NativeFailureJson(ex.Message);
        }
    }

    public static async Task<string> InspectAsync(string input, ushort delayMs = 0)
    {
        try
        {
            return await BTCPayServer.Plugins.BitcoinInspector.Native.BitcoinInspectorNative.InspectAsync(input ?? string.Empty, delayMs);
        }
        catch (Exception ex)
        {
            return NativeFailureJson(ex.Message);
        }
    }

    private static string NativeFailureJson(string message)
    {
        var escaped = (message ?? "native call failed")
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
        return $"{{\"ok\":false,\"error\":\"native call failed: {escaped}\"}}";
    }
}
