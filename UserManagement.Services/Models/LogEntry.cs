using System;
using UserManagement.Data.Enums;

namespace UserManagement.Services.Models;
public class LogEntry
{
    public long Id { get; set; }
    public long TargetUserId { get; set; }
    public string TargetUserName { get; set; } = default!;
    public ActionType Action { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAt { get; set; }
}
