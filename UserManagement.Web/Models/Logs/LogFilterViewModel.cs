using UserManagement.Services.Models;

namespace UserManagement.Web.Models.Logs;

public class LogFilterViewModel : LogFilter
{
    public bool DisplayUserFields { get; set; } = true;
}
