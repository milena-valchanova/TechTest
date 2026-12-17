using System;
using System.Collections.Generic;
using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Implementations;

namespace UserManagement.Data.Tests;

public class UserServiceTests
{
    [Fact]
    public void FilterByActive_WhenFilteringForActiveEntities_MustReturnOnlyActiveEntities()
    {
        // Arrange
        _ = SetupUsers([_activeUser, _nonActiveUser]);
        var service = CreateService();

        // Act
        var result = service.FilterByActive(true);

        // Assert
        result.Should().HaveCount(1);
        result.First().Should().BeSameAs(_activeUser);
    }

    [Fact]
    public void FilterByActive_WhenFilteringForNonActiveEntities_MustReturnOnlyNonActiveEntities()
    {
        // Arrange
        _ = SetupUsers([_activeUser, _nonActiveUser]);
        var service = CreateService();

        // Act
        var result = service.FilterByActive(false);

        // Assert
        result.Should().HaveCount(1);
        result.First().Should().BeSameAs(_nonActiveUser);
    }

    [Fact]
    public void GetAll_WhenContextReturnsEntities_MustReturnSameEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var users = SetupUsers();
        var service = CreateService();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAll();

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeSameAs(users);
    }

    private IQueryable<User> SetupUsers(IReadOnlyCollection<User> users)
    {
        var queryableUsers = users.AsQueryable();
        _dataContext
            .Setup(s => s.GetAll<User>())
            .Returns(queryableUsers);

        return queryableUsers;
    }

    private IQueryable<User> SetupUsers(string forename = "Johnny", string surname = "User", string email = "juser@example.com", bool isActive = true)
    {
        var users = new[]
        {
            new User
            {
                Forename = forename,
                Surname = surname,
                Email = email,
                IsActive = isActive
            }
        };

        return SetupUsers(users);
    }


    private readonly User _activeUser = new()
    {
        Forename = "Active",
        Surname = "User",
        DateOfBirth = new DateOnly(2002, 2, 2),
        Email = "active.user@example.com",
        IsActive = true
    };

    private readonly User _nonActiveUser = new()
    {
        Forename = "NonActive",
        Surname = "User",
        DateOfBirth = new DateOnly(2001, 1, 1),
        Email = "non.active.user@example.com",
        IsActive = false
    };

    private readonly Mock<IDataContext> _dataContext = new();
    private UserService CreateService() => new(_dataContext.Object);
}
