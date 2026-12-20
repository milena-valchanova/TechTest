using System;
using UserManagement.Services.Models;

namespace UserManagement.Services.Tests.Models;

internal class CreateUser : ICreateUser
{
    public string Forename { get; set; } = default!;
    public string Surname { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public bool IsActive { get; set; }
}
