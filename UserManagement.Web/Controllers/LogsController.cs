using UserManagement.Services.Interfaces;
using UserManagement.Web.Models.Logs;

namespace UserManagement.Web.Controllers;

[Route("logs")]
public class LogsController(ILogService _logService) : Controller
{
    [HttpGet]
    public ViewResult List()
    {
        var filter = new LogFilterViewModel();
        var items = _logService.GetAll(filter);

        var model = new LogEntriesViewModel(items, filter);

        return View(model);
    }

    [HttpPost("filter")]
    [ValidateAntiForgeryToken]
    public IActionResult Filter([Bind] LogFilterViewModel filter)
    {
        var items = _logService.GetAll(filter);

        var model = new LogEntriesViewModel(items, filter);

        return PartialView("_LogsTable", model);
    }
}
