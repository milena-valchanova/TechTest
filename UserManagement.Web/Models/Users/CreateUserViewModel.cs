using System;
using System.ComponentModel.DataAnnotations;
using UserManagement.Services.Models;

namespace UserManagement.Web.Models.Users;

public class CreateUserViewModel : ICreateUser
{
    [Display(Name = "Forename")]
    [Required]
    [MaxLength(30)]
    public string Forename { get; set; } = default!;

    [Display(Name = "Surname")]
    [Required]
    [MaxLength(30)]
    public string Surname { get; set; } = default!;

    [Display(Name = "Email")]
    [Required]
    [EmailAddress]
    [MaxLength(50)]
    public string Email { get; set; } = default!;

    [Required]
    [Display(Name = "Date Of Birth")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; }
}
