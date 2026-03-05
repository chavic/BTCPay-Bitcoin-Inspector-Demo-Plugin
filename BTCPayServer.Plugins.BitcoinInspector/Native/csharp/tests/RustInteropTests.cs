using System.Diagnostics;
using BTCPayServer.Plugins.BitcoinInspector.Native;
using Xunit;

namespace BTCPayServer.Plugins.BitcoinInspector.Native.Tests;

public class RustInteropTests
{
    [Fact]
    public void Sync_Call_ShouldReturnExpectedSummary()
    {
        var version = BitcoinInspectorNative.RustCoreVersion();
        Assert.StartsWith("bitcoin-inspector-native ", version);

        var summary = BitcoinInspectorNative.DescribeRawTx("0011223344");
        Assert.Equal("bytes=5 preview=0011223344", summary);
    }

    [Fact]
    public async Task Async_Call_ShouldReturnExpectedSummaryAfterDelay()
    {
        var txHex = "00112233445566778899aabbccddeeff0011";
        var stopwatch = Stopwatch.StartNew();

        var summary = await BitcoinInspectorNative.DescribeRawTxAsync(txHex, delayMs: 40);

        stopwatch.Stop();

        Assert.Equal("bytes=18 preview=0011223344556677...", summary);
        Assert.True(
            stopwatch.ElapsedMilliseconds >= 20,
            $"Expected async round-trip to include delay. Actual elapsed: {stopwatch.ElapsedMilliseconds}ms");
    }
}
