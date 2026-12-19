using System;
using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Services.Interfaces;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;

namespace UserManagement.WebMS.Controllers;

[Route("users")]
public class UsersController(IUserService _userService, ILogService _logService) : Controller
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

    [HttpGet("{id:long}")]
    public ViewResult Display(long id)
    {
        var user = _userService.GetById(id);

        var logsFilter = new LogFilterViewModel()
        {
            TargetUserId = id,
            DisplayUserFields = false
        };
        var logs = _logService.GetAll(logsFilter);

        var result = new UserDetailsViewModel()
        {
            Id = user.Id,
            Forename = user.Forename,
            Surname = user.Surname,
            DateOfBirth = user.DateOfBirth,
            Email = user.Email,
            IsActive = user.IsActive,
            Logs = new LogEntriesViewModel(logs, logsFilter)
        };
        return View(result);
    }

    [HttpGet("update/{id:long}")]
    public ViewResult Update(long id)
    {
        var user = _userService.GetById(id);
        return View(new UpdateUserViewModel()
        {
            Id = user.Id,
            Forename = user.Forename,
            Surname = user.Surname,
            DateOfBirth = user.DateOfBirth,
            Email = user.Email,
            IsActive = user.IsActive
        });
    }

    [HttpPost("update/{id:long}")]
    [ValidateAntiForgeryToken]
    public IActionResult UpdatePost([FromRoute] long id, [Bind] UpdateUserViewModel user)
    {
        if (id != user.Id)
        {
            throw new InvalidOperationException("Invalid Id");
        }
        if (!ModelState.IsValid)
        {
            return View("Update", user);
        }
        _userService.Update(user);
        return RedirectToAction(nameof(List));
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePost([Bind] CreateUserViewModel user)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", user);
        }
        _userService.Create(user);
        return RedirectToAction(nameof(List));
    }

    [HttpGet("delete/{id:long}")]
    public IActionResult Delete(long id)
    {
        var user = _userService.GetById(id);
        return View(MapUser(user));
    }

    [HttpPost("delete/{id:long}")]
    [ValidateAntiForgeryToken]
    public IActionResult DeletePost(long id)
    {
        _userService.DeleteById(id);
        return RedirectToAction(nameof(List));
    }

    private static UserListItemViewModel MapUser(User user)
        => new ()
        {
            Id = user.Id,
            Forename = user.Forename,
            Surname = user.Surname,
            DateOfBirth = user.DateOfBirth,
            Email = user.Email,
            IsActive = user.IsActive
        };

    private static UserListViewModel MapUserList(IQueryable<User> users)
    {
        var items = users.Select(p => MapUser(p));

        return new UserListViewModel
        {
            Items = [.. items]
        };
    }
}
