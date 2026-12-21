using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UserManagement.Data.Entities;
using UserManagement.Data.Enums;

namespace UserManagement.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IDataContext
{
    protected override void OnModelCreating(ModelBuilder model)
        => model.Entity<User>().HasData(new[]
        {
            new User { Id = 1, Forename = "Peter", Surname = "Loew", DateOfBirth = new DateOnly(1990, 1, 2), Email = "ploew@example.com", IsActive = true },
            new User { Id = 2, Forename = "Benjamin Franklin", Surname = "Gates", DateOfBirth = new DateOnly(1991, 2, 3), Email = "bfgates@example.com", IsActive = true },
            new User { Id = 3, Forename = "Castor", Surname = "Troy", DateOfBirth = new DateOnly(1992, 3, 4), Email = "ctroy@example.com", IsActive = false },
            new User { Id = 4, Forename = "Memphis", Surname = "Raines", DateOfBirth = new DateOnly(1993, 4, 5), Email = "mraines@example.com", IsActive = true },
            new User { Id = 5, Forename = "Stanley", Surname = "Goodspeed", DateOfBirth = new DateOnly(1994, 5, 6), Email = "sgodspeed@example.com", IsActive = true },
            new User { Id = 6, Forename = "H.I.", Surname = "McDunnough", DateOfBirth = new DateOnly(1994, 6, 7), Email = "himcdunnough@example.com", IsActive = true },
            new User { Id = 7, Forename = "Cameron", Surname = "Poe", DateOfBirth = new DateOnly(1995, 7, 8), Email = "cpoe@example.com", IsActive = false },
            new User { Id = 8, Forename = "Edward", Surname = "Malus", DateOfBirth = new DateOnly(1996, 8, 9), Email = "emalus@example.com", IsActive = false },
            new User { Id = 9, Forename = "Damon", Surname = "Macready", DateOfBirth = new DateOnly(1997, 9, 10), Email = "dmacready@example.com", IsActive = false },
            new User { Id = 10, Forename = "Johnny", Surname = "Blaze", DateOfBirth = new DateOnly(1998, 10, 11), Email = "jblaze@example.com", IsActive = true },
            new User { Id = 11, Forename = "Robin", Surname = "Feld", DateOfBirth = new DateOnly(1999, 11, 12), Email = "rfeld@example.com", IsActive = true },
        });

    public DbSet<User>? Users { get; set; }
    public DbSet<Log>? Logs { get; set; }

    public IQueryable<TEntity> GetAll<TEntity>() where TEntity : class
        => base.Set<TEntity>();

    public async Task CreateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : class
    {
        base.Add(entity);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : class
    {
        base.Update(entity);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : class
    {
        base.Remove(entity);
        await SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => AuditEntityChanges(cancellationToken);

    private async Task<int> AuditEntityChanges(CancellationToken cancellationToken = default)
    {
        await using var transaction = await Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var changesToTrack = ChangeTracker
                .Entries()
                .Where(t => t.Entity is User)
                .Where(t => _entityStatesToTrack.Contains(t.State))
                .Select(change => new
                {
                    User = change.Entity,
                    State = change.State,
                    Log = CreateAuditLog(change)
                })
                .ToList();

            var result = await base.SaveChangesAsync(cancellationToken);

            foreach (var change in changesToTrack)
            {
                if (change.State == EntityState.Added)
                {
                    var user = (User)change.User;
                    change.Log.TargetUserId = user.Id;
                    change.Log.NewValues = JsonSerializer.Serialize(user);
                }
                Logs!.Add(change.Log);
            }
            await base.SaveChangesAsync(cancellationToken);

            // Commit transaction
            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static Log CreateAuditLog(EntityEntry change)
    {
        var user = (User)change.Entity;
        var log = new Log()
        {
            TargetUserId = user.Id,
            TargetUserName = user.Forename + " " + user.Surname,
            CreatedAt = DateTime.UtcNow
        };
        if (change.State == EntityState.Added)
        {
            log.Action = ActionType.Created;
            log.NewValues = JsonSerializer.Serialize(user);
        }
        if (change.State == EntityState.Modified)
        {
            log.Action = ActionType.Updated;
            log.NewValues = JsonSerializer.Serialize(user);
            log.OldValues = JsonSerializer.Serialize((User)change.OriginalValues.ToObject());
        }
        if (change.State == EntityState.Deleted)
        {
            log.Action = ActionType.Deleted;
            log.OldValues = JsonSerializer.Serialize((User)change.OriginalValues.ToObject());
        }
        return log;
    }

    private readonly HashSet<EntityState> _entityStatesToTrack = [ EntityState.Added, EntityState.Modified, EntityState.Deleted ];
}
