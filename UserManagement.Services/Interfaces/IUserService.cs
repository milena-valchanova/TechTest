using System.Linq;
using UserManagement.Models;

namespace UserManagement.Services.Domain.Interfaces;

public interface IUserService 
{
    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    IQueryable<User> FilterByActive(bool isActive);
    IQueryable<User> GetAll();
}
