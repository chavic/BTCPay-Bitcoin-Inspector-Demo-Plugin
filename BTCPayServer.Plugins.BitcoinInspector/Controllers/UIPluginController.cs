using System.Threading;
using System.Threading.Tasks;
using BTCPayServer.Abstractions.Constants;
using BTCPayServer.Client;
using BTCPayServer.Plugins.BitcoinInspector.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BTCPayServer.Plugins.BitcoinInspector;

[Route("~/plugins/rustinspector")]
[Authorize(AuthenticationSchemes = AuthenticationSchemes.Cookie, Policy = Policies.CanModifyServerSettings)]
public class UIPluginController : Controller
{
    private readonly RustInspectorService _rustInspectorService;

    public UIPluginController(RustInspectorService rustInspectorService)
    {
        _rustInspectorService = rustInspectorService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new PluginPageViewModel
        {
            NativeVersion = _rustInspectorService.GetVersion(),
        });
    }

    [HttpGet("inspect")]
    public async Task<IActionResult> Inspect([FromQuery] string input, CancellationToken cancellationToken = default)
    {
        var json = await _rustInspectorService.InspectAsync(input ?? string.Empty, cancellationToken);
        return Content(json, "application/json");
    }
}

public class PluginPageViewModel { public string NativeVersion { get; set; } = string.Empty; }
