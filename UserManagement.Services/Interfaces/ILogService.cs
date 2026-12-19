using UserManagement.Services.Models;

namespace UserManagement.Services.Interfaces;

public interface ILogService
{
    LogEntries GetAll(LogFilter filter);
}
