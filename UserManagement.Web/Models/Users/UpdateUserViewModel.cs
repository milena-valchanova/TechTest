using System.ComponentModel.DataAnnotations;
using UserManagement.Services.Models;

namespace UserManagement.Web.Models.Users;

public class UpdateUserViewModel : CreateUserViewModel, IUpdateUser
{
    [Display(Name = "Id")]
    [Required]
    [Range(1, long.MaxValue)]
    public long Id { get; set; }
}
