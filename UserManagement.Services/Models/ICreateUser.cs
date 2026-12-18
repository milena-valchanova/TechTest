using System;

namespace UserManagement.Services.Models;
public interface ICreateUser
{
    string Forename { get; }

    string Surname { get; }

    string Email { get; }

    DateOnly DateOfBirth { get; }

    bool IsActive { get; }
}
