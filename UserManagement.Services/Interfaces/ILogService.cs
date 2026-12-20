using System.Threading;
using System.Threading.Tasks;
using UserManagement.Services.Models;

namespace UserManagement.Services.Interfaces;

public interface ILogService
{
    Task<LogEntries> GetAllAsync(LogFilter filter, CancellationToken cancellationToken = default);
}
