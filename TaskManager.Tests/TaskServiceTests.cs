using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Web.Data;
using TaskManager.Web.Services;

namespace TaskManager.Tests;

public class TaskServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();

        _taskService = new TaskService(_dbContext);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddTaskToDatabase()
    {
        var created = await _taskService.CreateAsync("Pipeline beállítása", "GitHub Actions CI/CD");

        Assert.True(created.Id > 0);
        Assert.Equal("Pipeline beállítása", created.Title);
        Assert.Equal("GitHub Actions CI/CD", created.Description);
        Assert.False(created.IsCompleted);

        var all = await _taskService.GetAllAsync();
        Assert.Single(all);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenTitleIsEmpty()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _taskService.CreateAsync("   "));
    }

    [Fact]
    public async Task ToggleCompletedAsync_ShouldFlipStatus()
    {
        var task = await _taskService.CreateAsync("Tesztelés");
        Assert.False(task.IsCompleted);

        var toggledToDone = await _taskService.ToggleCompletedAsync(task.Id);
        Assert.True(toggledToDone);

        var tasksAfterDone = await _taskService.GetAllAsync();
        Assert.True(tasksAfterDone.First().IsCompleted);

        var toggledBack = await _taskService.ToggleCompletedAsync(task.Id);
        Assert.True(toggledBack);

        var tasksAfterReopen = await _taskService.GetAllAsync();
        Assert.False(tasksAfterReopen.First().IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveTask()
    {
        var task = await _taskService.CreateAsync("Törlendő feladat");

        var deleted = await _taskService.DeleteAsync(task.Id);
        Assert.True(deleted);

        var remaining = await _taskService.GetAllAsync();
        Assert.Empty(remaining);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
