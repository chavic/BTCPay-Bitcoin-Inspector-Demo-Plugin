using BTCPayServer.Abstractions.Contracts;
using BTCPayServer.Abstractions.Models;
using BTCPayServer.Abstractions.Services;
using BTCPayServer.Plugins.BitcoinInspector.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BTCPayServer.Plugins.BitcoinInspector;

public class Plugin : BaseBTCPayServerPlugin
{
    public override IBTCPayServerPlugin.PluginDependency[] Dependencies { get; } =
    {
        new IBTCPayServerPlugin.PluginDependency { Identifier = nameof(BTCPayServer), Condition = ">=1.12.0" }
    };

    public override void Execute(IServiceCollection services)
    {
        services.AddSingleton<IUIExtension>(new UIExtension("BitcoinInspectorServerNav", "server-nav"));
        services.AddHostedService<ApplicationPartsLogger>();
        services.AddSingleton<RustInspectorService>();
    }
}
