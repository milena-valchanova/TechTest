using System;
using System.ComponentModel.DataAnnotations;

namespace UserManagement.Web.Models.Users;

public class UserListViewModel
{
    public List<UserListItemViewModel> Items { get; set; } = new();
}

public class UserListItemViewModel
{
    [Display(Name = "Id")]
    public long Id { get; set; }

    [Display(Name = "Forename")]
    public string? Forename { get; set; }

    [Display(Name = "Surname")]
    public string? Surname { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Date Of Birth")]
    public DateOnly DateOfBirth { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; }
}
