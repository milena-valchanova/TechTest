using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Services.Models;

namespace UserManagement.Services.Domain.Implementations;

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

    public User GetById(long id, bool isReadOnly = true)
        => GetAll(isReadOnly)
            .Where(p => p.Id == id)
            .FirstOrDefault()
            ?? throw new KeyNotFoundException("User is not found");

    public void Create(ICreateUser createUser)
    {
        var user = new User()
        {
            Forename = createUser.Forename,
            Surname = createUser.Surname,
            Email = createUser.Email,
            DateOfBirth = createUser.DateOfBirth,
            IsActive = createUser.IsActive
        };
        _dataAccess.Create(user);
    }

    public void Update(IUpdateUser updateUser)
    {
        var user = GetById(updateUser.Id, isReadOnly: false);
        user.Forename = updateUser.Forename;
        user.Surname = updateUser.Surname;
        user.Email = updateUser.Email;
        user.DateOfBirth = updateUser.DateOfBirth;
        user.IsActive = updateUser.IsActive;
        _dataAccess.Update(user);
    }
    public void DeleteById(long userId)
    {
        var user = GetById(userId, isReadOnly: false);
        _dataAccess.Delete(user);
    }
}
