using System.Text.Json;
using BTCPayServer.Plugins.BitcoinInspector.Services;
using Xunit;

namespace BTCPayServer.Plugins.BitcoinInspector.Native.Tests;

public class RustInteropTests
{
    [Fact]
    public void Sync_Call_ShouldInspectAddress()
    {
        var version = RustInspectorNative.GetVersion();
        Assert.StartsWith("bitcoin-inspector-native ", version);

        var json = RustInspectorNative.Inspect("1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa");
        using var doc = JsonDocument.Parse(json);

        Assert.True(doc.RootElement.GetProperty("ok").GetBoolean());
        var result = doc.RootElement.GetProperty("result");
        Assert.Equal("address", result.GetProperty("input_kind").GetString());
        Assert.Equal("mainnet", result.GetProperty("network_guess").GetString());
        Assert.Equal("p2pkh", result.GetProperty("address_type").GetString());
        Assert.False(string.IsNullOrWhiteSpace(result.GetProperty("script_pub_key").GetString()));
    }

    [Fact]
    public async Task Async_Call_ShouldInspectBip21AndDetectPayjoinParam()
    {
        var service = new RustInspectorService();
        var json = await service.InspectAsync(
            "bitcoin:1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa?amount=0.001&label=Demo&message=Hello&pj=https%3A%2F%2Fexample.com%2Fpj",
            TestContext.Current.CancellationToken);

        using var doc = JsonDocument.Parse(json);
        Assert.True(doc.RootElement.GetProperty("ok").GetBoolean());

        var result = doc.RootElement.GetProperty("result");
        Assert.Equal("bip21", result.GetProperty("input_kind").GetString());
        Assert.Equal("mainnet", result.GetProperty("network_guess").GetString());

        var bip21 = result.GetProperty("bip21");
        Assert.Equal("0.001", bip21.GetProperty("amount").GetString());
        Assert.Equal("Demo", bip21.GetProperty("label").GetString());
        Assert.True(bip21.GetProperty("has_payjoin").GetBoolean());
    }
}
