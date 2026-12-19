using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Entities;
using UserManagement.Services.Interfaces;
using UserManagement.Services.Models;

namespace UserManagement.Services.Implementations;
internal class LogService(IDataContext _dataAccess) : ILogService
{
    private readonly int _sizeLimit = 100;

    public LogEntries GetAll(LogFilter filter)
    {
        ValidatePaginationParameters(filter);

        var offset = filter.Page * filter.Size;
        var entities = GetFiltered(filter)
            .OrderByDescending(p => p.Id)
            .Skip(offset)
            .Take(filter.Size)
            .Select(p => new LogEntry()
            {
                Id = p.Id,
                TargetUserId = p.TargetUserId,
                TargetUserName = p.TargetUserName,
                Action = p.Action,
                OldValues = p.OldValues,
                NewValues = p.NewValues,
                CreatedAt = p.CreatedAt
            })
            .AsNoTracking()
            .ToArray();

        return new LogEntries()
        {
            Logs = entities,
            Total = GetFiltered(filter).Count()
        };
    }

    private IQueryable<Log> GetFiltered(LogFilter filter)
    {
        var result = _dataAccess
            .GetAll<Log>();
        if (filter.TargetUserId.HasValue)
        {
            result = result.Where(p => p.TargetUserId == filter.TargetUserId);
        }
        if (!string.IsNullOrWhiteSpace(filter.TargetUserName))
        {
            var username = filter.TargetUserName.Trim();
            result = result.Where(p => p.TargetUserName.Contains(username));
        }
        if (filter.CreatedFrom.HasValue)
        {
            result = result.Where(p => p.CreatedAt >= filter.CreatedFrom.Value);
        }
        if (filter.CreatedTo.HasValue)
        {
            result = result.Where(p => p.CreatedAt <= filter.CreatedTo.Value);
        }
        return result;
    }

    private void ValidatePaginationParameters(LogFilter filter)
    {
        if (filter.Page < 0)
        {
            throw new ArgumentException($"{nameof(filter.Page)} should be greater or equal to 0.");
        }
        if (filter.Size <= 0)
        {
            throw new ArgumentException($"{nameof(filter.Size)} should have positive value.");
        }
        if (filter.Size > _sizeLimit)
        {
            throw new ArgumentException($"{nameof(filter.Size)} should be less than {_sizeLimit}.");
        }
    }
}
