using MockQueryable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UserManagement.Data;
using UserManagement.Data.Entities;
using UserManagement.Services.Implementations;
using UserManagement.Services.Tests.Models;

namespace UserManagement.Services.Tests;

public class UserServiceTests
{
    [Fact]
    public void FilterByActive_WhenFilteringForActiveEntities_MustReturnOnlyActiveEntities()
    {
        // Arrange
        _ = SetupUsers();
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
        _ = SetupUsers();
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

    [Fact]
    public async Task GetByIdAsync_WhenUserExists_MustReturnEntity()
    {
        // Arrange
        _ = SetupUsers();
        var service = CreateService();

        // Act
        var result = await service.GetByIdAsync(_nonActiveUser.Id);

        // Assert
        result.Should().BeSameAs(_nonActiveUser);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_MustThrowException()
    {
        // Arrange
        _ = SetupUsers();
        var service = CreateService();

        // Act
        var result = () => service.GetByIdAsync(long.MaxValue);

        // Assert
        await result.Should().ThrowAsync<KeyNotFoundException>();
        _dataContext.Verify(p => p.DeleteAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_MustAddNewEntityToDb()
    {
        // Arrange
        var service = CreateService();
        var user = new CreateUser()
        {
            Forename = "Test",
            Surname = "Test",
            DateOfBirth = new DateOnly(1990, 10, 10),
            Email = "test@example.com",
            IsActive = true
        };

        // Act
        await service.CreateAsync(user);

        // Assert
        _dataContext.Verify(
            p => p.CreateAsync(
                It.Is<User>(u =>
                    u.Forename == user.Forename &&
                    u.Surname == user.Surname &&
                    u.Email == user.Email &&
                    u.IsActive == user.IsActive &&
                    u.DateOfBirth == user.DateOfBirth
                ),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenEntityExists_MustUpdateEntityToDb()
    {
        // Arrange
        _ = SetupUsers();
        var service = CreateService();
        var user = new UpdateUser()
        {
            Id = _activeUser.Id,
            Forename = "Test",
            Surname = "Test",
            DateOfBirth = new DateOnly(1990, 10, 10),
            Email = "test@example.com",
            IsActive = true
        };

        // Act
        await service.UpdateAsync(user);

        // Assert
        _dataContext.Verify(
            p => p.UpdateAsync(
                It.Is<User>(u =>
                    u.Id == user.Id &&
                    u.Forename == user.Forename &&
                    u.Surname == user.Surname &&
                    u.Email == user.Email &&
                    u.IsActive == user.IsActive &&
                    u.DateOfBirth == user.DateOfBirth
                ),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenEntityDoesNotExist_MustThrowAnException()
    {
        // Arrange
        _ = SetupUsers();

        var service = CreateService();
        var user = new UpdateUser()
        {
            Id = long.MaxValue,
            Forename = "Test",
            Surname = "Test",
            DateOfBirth = new DateOnly(1990, 10, 10),
            Email = "test@example.com",
            IsActive = true
        };

        // Act
        var result = () => service.UpdateAsync(user);

        // Assert
        await result.Should().ThrowAsync<KeyNotFoundException>();
        _dataContext.Verify(
            p => p.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteByIdAsync_WhenUserExists_MustRemoveFromDb()
    {
        // Arrange
        _ = SetupUsers();
        var service = CreateService();

        // Act
        await service.DeleteByIdAsync(_activeUser.Id);

        // Assert
        _dataContext.Verify(p => p.DeleteAsync(_activeUser, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteByIdAsync_WhenUserDoesNotExist_MustThrowException()
    {
        // Arrange
        _ = SetupUsers();
        var service = CreateService();

        // Act
        var result = () => service.DeleteByIdAsync(long.MaxValue);

        // Assert
        await result.Should().ThrowAsync<KeyNotFoundException>();
    }

    private IQueryable<User> SetupUsers()
    {
        var users = new[]
        {
            _activeUser,
            _nonActiveUser,
        }
        .BuildMock();

        _dataContext
            .Setup(s => s.GetAll<User>())
            .Returns(users);

        return users;
    }


    private readonly User _activeUser = new()
    {
        Id = 2,
        Forename = "Active",
        Surname = "User",
        DateOfBirth = new DateOnly(2002, 2, 2),
        Email = "active.user@example.com",
        IsActive = true
    };

    private readonly User _nonActiveUser = new()
    {
        Id = 3,
        Forename = "NonActive",
        Surname = "User",
        DateOfBirth = new DateOnly(2001, 1, 1),
        Email = "non.active.user@example.com",
        IsActive = false
    };

    private readonly Mock<IDataContext> _dataContext = new();
    private UserService CreateService() => new(_dataContext.Object);
}
