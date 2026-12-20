using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UserManagement.Data.Entities;
using UserManagement.Services.Models;

namespace UserManagement.Services.Interfaces;

public interface IUserService 
{
    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    IQueryable<User> FilterByActive(bool isActive);
    IQueryable<User> GetAll(bool isReadOnly = true);
    Task<User> GetByIdAsync(long id, bool isReadOnly = true, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(long userId, CancellationToken cancellationToken = default);
    Task CreateAsync(ICreateUser createUser, CancellationToken cancellationToken = default);
    Task UpdateAsync(IUpdateUser updateUser, CancellationToken cancellationToken = default);
}
