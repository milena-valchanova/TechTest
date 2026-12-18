using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Models;

namespace UserManagement.Services.Domain.Interfaces;

public interface IUserService 
{
    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    IQueryable<User> FilterByActive(bool isActive);
    IQueryable<User> GetAll(bool isReadOnly = true);
    User GetById(long id, bool isReadOnly = true);
    void DeleteById(long userId);
    void Create(ICreateUser createUser);
    void Update(IUpdateUser updateUser);
}
