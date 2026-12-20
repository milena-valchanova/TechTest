using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Entities;
using UserManagement.Services.Interfaces;
using UserManagement.Services.Models;

namespace UserManagement.Services.Implementations;

public class UserService(IDataContext _dataAccess) : IUserService
{
    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public IQueryable<User> FilterByActive(bool isActive)
        => GetAll().Where(u => u.IsActive == isActive);

    public IQueryable<User> GetAll(bool isReadOnly = true)
    {
        var result = _dataAccess.GetAll<User>();
        if (isReadOnly)
        {
            result = result.AsNoTracking();
        }
        return result;  
    }

    public async Task<User> GetByIdAsync(long id, bool isReadOnly = true, CancellationToken cancellationToken = default)
    {
        var user = await GetAll(isReadOnly)
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        return user ?? throw new KeyNotFoundException("User is not found");
    }

    public async Task CreateAsync(ICreateUser createUser, CancellationToken cancellationToken = default)
    {
        var user = new User()
        {
            Forename = createUser.Forename,
            Surname = createUser.Surname,
            Email = createUser.Email,
            DateOfBirth = createUser.DateOfBirth,
            IsActive = createUser.IsActive
        };
        await _dataAccess.CreateAsync(user, cancellationToken);
    }

    public async Task UpdateAsync(IUpdateUser updateUser, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(updateUser.Id, isReadOnly: false, cancellationToken);
        user.Forename = updateUser.Forename;
        user.Surname = updateUser.Surname;
        user.Email = updateUser.Email;
        user.DateOfBirth = updateUser.DateOfBirth;
        user.IsActive = updateUser.IsActive;
        await _dataAccess.UpdateAsync(user, cancellationToken);
    }
    public async Task DeleteByIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(userId, isReadOnly: false, cancellationToken);
        await _dataAccess.DeleteAsync(user, cancellationToken);
    }
}
