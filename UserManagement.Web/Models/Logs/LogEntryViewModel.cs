using System;
using System.ComponentModel.DataAnnotations;
using UserManagement.Data.Enums;
using UserManagement.Services.Models;

namespace UserManagement.Web.Models.Logs;

public class LogEntryViewModel(LogEntry logEntry)
{
    [Display(Name = "Log Id")]
    public long Id { get; init; } = logEntry.Id;

    [Display(Name = "User Id")]
    public long TargetUserId { get; init; } = logEntry.TargetUserId;

    [Display(Name = "User Name")]
    public string TargetUserName { get; init; } = logEntry.TargetUserName;

    [Display(Name = "Action")]
    public ActionType Action { get; init; } = logEntry.Action;

    [Display(Name = "Old Values")]
    public string? OldValues { get; init; } = logEntry.OldValues;

    [Display(Name = "New Values")]
    public string? NewValues { get; init; } = logEntry.NewValues;

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; init; } = logEntry.CreatedAt;
}
