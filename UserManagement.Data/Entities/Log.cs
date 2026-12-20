using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data.Enums;

namespace UserManagement.Data.Entities;

[Index(nameof(TargetUserId))]
[Index(nameof(CreatedAt))]
public class Log
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Range(0, long.MaxValue)]
    public long TargetUserId { get; set; }

    [MaxLength(100)]
    public string TargetUserName { get; set; } = default!;

    public ActionType Action { get; set; }

    [MaxLength(2000)]
    public string? OldValues { get; set; }

    [MaxLength(2000)]
    public string? NewValues { get; set; }

    public DateTime CreatedAt { get; set; }
}
