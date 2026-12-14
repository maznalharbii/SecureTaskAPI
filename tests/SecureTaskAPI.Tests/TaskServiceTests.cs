
using Xunit;
using SecureTaskAPI.Api.Models;
using SecureTaskAPI.Api.Services;

namespace SecureTaskAPI.Tests;

public class TaskServiceTests
{
    // Test 1: Add Task
    [Fact]
    public void Add_ShouldAddTask()
    {
        // Arrange
        var service = new TaskService();

        var task = new TaskItem
        {
            Id = 1,
            Title = "Learn C#"
        };

        // Act
        service.Add(task);

        // Assert
        Assert.Single(service.GetAll());
    }

    // Test 2: Get All Tasks
    [Fact]
    public void GetAll_ShouldReturnAllTasks()
    {
        // Arrange
        var service = new TaskService();

        service.Add(new TaskItem
        {
            Id = 1,
            Title = "Learn C#"
        });

        service.Add(new TaskItem
        {
            Id = 2,
            Title = "Learn DevSecOps"
        });

        // Act
        var result = service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    // Test 3: Get Task By ID
    [Fact]
    public void GetById_ShouldReturnCorrectTask()
    {
        // Arrange
        var service = new TaskService();

        service.Add(new TaskItem
        {
            Id = 1,
            Title = "Learn C#"
        });

        // Act
        var result = service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Learn C#", result.Title);
    }

    // Test 4: Update Task
    [Fact]
    public void Update_ShouldUpdateTask()
    {
        // Arrange
        var service = new TaskService();

        service.Add(new TaskItem
        {
            Id = 1,
            Title = "Learn C#"
        });

        var updatedTask = new TaskItem
        {
            Title = "Learn DevSecOps",
            IsCompleted = true
        };

        // Act
        var result = service.Update(1, updatedTask);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Learn DevSecOps", result.Title);
        Assert.True(result.IsCompleted);
    }

    // Test 5: Delete Task
    [Fact]
    public void Delete_ShouldRemoveTask()
    {
        // Arrange
        var service = new TaskService();

        service.Add(new TaskItem
        {
            Id = 1,
            Title = "Learn C#"
        });

        // Act
        var result = service.Delete(1);

        // Assert
        Assert.True(result);
        Assert.Empty(service.GetAll());
    }

    // Test 6: Get Nonexistent Task
    [Fact]
    public void GetById_ShouldReturnNull_WhenTaskNotFound()
    {
        // Arrange
        var service = new TaskService();

        // Act
        var result = service.GetById(999);

        // Assert
        Assert.Null(result);
    }

    // Test 7: Update Nonexistent Task
    [Fact]
    public void Update_ShouldReturnNull_WhenTaskNotFound()
    {
        // Arrange
        var service = new TaskService();

        var task = new TaskItem
        {
            Title = "Updated Task"
        };

        // Act
        var result = service.Update(999, task);

        // Assert
        Assert.Null(result);
    }

    // Test 8: Delete Nonexistent Task
    [Fact]
    public void Delete_ShouldReturnFalse_WhenTaskNotFound()
    {
        // Arrange
        var service = new TaskService();

        // Act
        var result = service.Delete(999);

        // Assert
        Assert.False(result);
    }
}
