using System.Threading;
using System.Threading.Tasks;
using UserManagement.Services.Interfaces;
using UserManagement.Web.Models.Logs;

namespace UserManagement.Web.Controllers;

[Route("logs")]
public class LogsController(ILogService _logService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken = default)
    {
        var filter = new LogFilterViewModel();
        var items = await _logService.GetAllAsync(filter, cancellationToken);

        var model = new LogEntriesViewModel(items, filter);

        return View(model);
    }

    [HttpPost("filter")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Filter([Bind] LogFilterViewModel filter)
    {
        var items = await _logService.GetAllAsync(filter);

        var model = new LogEntriesViewModel(items, filter);

        return PartialView("_LogsTable", model);
    }
}
