using System.Threading;
using System.Threading.Tasks;

namespace BTCPayServer.Plugins.BitcoinInspector.Services;

public class RustInspectorService
{
    public string GetVersion() => RustInspectorNative.GetVersion();

    public string Inspect(string input) => RustInspectorNative.Inspect(input);

    public async Task<string> InspectAsync(string input, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await RustInspectorNative.InspectAsync(input, 0);
    }
}
