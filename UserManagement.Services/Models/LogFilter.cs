using System;

namespace UserManagement.Services.Models;

public class LogFilter
{
    public int Page { get; set; } = 0;

    public int Size { get; set; } = 10;

    public long? TargetUserId { get; set; }

    public string? TargetUserName { get; set; }

    public DateTime? CreatedFrom { get; set; }

    public DateTime? CreatedTo { get; set; }
}
