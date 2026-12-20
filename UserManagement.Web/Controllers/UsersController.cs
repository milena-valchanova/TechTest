using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data.Entities;
using UserManagement.Services.Interfaces;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;

namespace UserManagement.Web.Controllers;

[Route("users")]
public class UsersController(IUserService _userService, ILogService _logService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery]bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var items = isActive.HasValue
            ? _userService.FilterByActive(isActive.Value)
            : _userService.GetAll();

        var model = await MapUserList(items, cancellationToken);

        return View(model);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Display(long id, CancellationToken cancellationToken = default)
    {
        var user = await _userService.GetByIdAsync(id, cancellationToken: cancellationToken);

        var logsFilter = new LogFilterViewModel()
        {
            TargetUserId = id,
            DisplayUserFields = false
        };
        var logs = await _logService.GetAllAsync(logsFilter, cancellationToken);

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
    public async Task<IActionResult> Update(long id, CancellationToken cancellationToken = default)
    {
        var user = await _userService.GetByIdAsync(id, cancellationToken: cancellationToken);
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
    public async Task<IActionResult> UpdatePost([FromRoute] long id, [Bind] UpdateUserViewModel user, CancellationToken cancellationToken = default)
    {
        if (id != user.Id)
        {
            throw new InvalidOperationException("Invalid Id");
        }
        if (!ModelState.IsValid)
        {
            return View("Update", user);
        }
        await _userService.UpdateAsync(user, cancellationToken);
        return RedirectToAction(nameof(List));
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePost([Bind] CreateUserViewModel user, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", user);
        }
        await _userService.CreateAsync(user, cancellationToken);
        return RedirectToAction(nameof(List));
    }

    [HttpGet("delete/{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken = default)
    {
        var user = await _userService.GetByIdAsync(id, cancellationToken: cancellationToken);
        return View(MapUser(user));
    }

    [HttpPost("delete/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePost(long id, CancellationToken cancellationToken = default)
    {
        await _userService.DeleteByIdAsync(id, cancellationToken);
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

    private static async Task <UserListViewModel> MapUserList(IQueryable<User> users, CancellationToken cancellationToken)
    {
        var items = await users
            .Select(p => MapUser(p))
            .ToListAsync(cancellationToken);

        return new UserListViewModel
        {
            Items = items
        };
    }
}
