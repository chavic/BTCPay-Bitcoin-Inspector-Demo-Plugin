using System.Threading;
using System.Threading.Tasks;

namespace BTCPayServer.Plugins.BitcoinInspector.Services;

public class RustInspectorService
{
    public string GetVersion() => RustInspectorNative.GetVersion();

    public string Inspect(string input) => RustInspectorNative.Inspect(input);

    public Task<string> InspectAsync(string input, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => RustInspectorNative.Inspect(input), cancellationToken);
    }
}
