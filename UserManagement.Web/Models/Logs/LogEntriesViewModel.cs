using System;
using System.Linq;
using UserManagement.Services.Models;

namespace UserManagement.Web.Models.Logs;

public class LogEntriesViewModel(LogEntries logEntries, LogFilterViewModel logFilter)
{
    public LogFilterViewModel Filter { get; set; } = logFilter;

    public IReadOnlyCollection<LogEntryViewModel> Logs { get; init; } = [.. logEntries
        .Logs
        .Select(p => new LogEntryViewModel(p))];

    public long Total { get; init; } = logEntries.Total;

    public long NumberOfPages => (long)Math.Ceiling((double)Total / Filter.Size);

    public IReadOnlyCollection<int> SupportedPageSizes = [1, 10, 20];
}
