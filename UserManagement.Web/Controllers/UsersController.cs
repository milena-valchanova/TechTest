using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Users;

namespace UserManagement.WebMS.Controllers;

[Route("users")]
public class UsersController(IUserService _userService) : Controller
{
    [HttpGet]
    public ViewResult List([FromQuery]bool? isActive = null)
    {
        var items = isActive.HasValue
            ? _userService.FilterByActive(isActive.Value)
            : _userService.GetAll();

        var model = MapUserList(items);

        return View(model);
    }

    private static UserListViewModel MapUserList(IQueryable<User> users)
    {
         var items = users.Select(p => new UserListItemViewModel
         {
             Id = p.Id,
             Forename = p.Forename,
             Surname = p.Surname,
             DateOfBirth = p.DateOfBirth,
             Email = p.Email,
             IsActive = p.IsActive
         });

        return new UserListViewModel
        {
            Items = [.. items]
        };
    }
}
