using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.NotEqual(goals[1], result.Value);
    }

    [Fact]
    public async Task GetForUser()
    {
        // Arrange: two goals for the requested user and one for another user.
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        var userId = users[0].Id!;
        goals[0].UserId = userId;
        goals[1].UserId = userId;
        goals[2].UserId = users[1].Id;
        goals[0].Icon = "🏠";
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        controller.ControllerContext.HttpContext =
            new Microsoft.AspNetCore.Http.DefaultHttpContext();
        var result = await controller.GetForUser(userId);

        // Assert: only the requested user's goals appear, with the icon unchanged.
        Assert.NotNull(result);
        Assert.Equal(2, result!.Count);
        Assert.Equal(new[] { goals[0].Id, goals[1].Id }, result.Select(goal => goal.Id));
        Assert.All(result, goal => Assert.Equal(userId, goal.UserId));
        Assert.DoesNotContain(result, goal => goal.Id == goals[2].Id);
        Assert.Equal("🏠", result[0].Icon);
    }

    [Fact]
    public async Task GetForUserWithoutGoals()
    {
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        goals.ForEach(goal => goal.UserId = users[0].Id);
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        var result = await controller.GetForUser(users[1].Id!);

        Assert.NotNull(result);
        Assert.Empty(result!);
    }
}