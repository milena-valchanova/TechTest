using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;

namespace UserManagement.Services.Domain.Implementations;

public class UserService : IUserService
{
    private readonly IDataContext _dataAccess;
    public UserService(IDataContext dataAccess) => _dataAccess = dataAccess;

    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public IQueryable<User> FilterByActive(bool isActive)
        => GetAll().Where(u => u.IsActive == isActive);

    public IQueryable<User> GetAll()
        => _dataAccess.GetAll<User>().AsNoTracking();
}
