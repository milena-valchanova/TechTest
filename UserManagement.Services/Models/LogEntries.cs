using System.Collections.Generic;

namespace UserManagement.Services.Models;
public class LogEntries
{
    public IReadOnlyCollection<LogEntry> Logs { get; set; } = [];

    public long Total { get; set; }
}
