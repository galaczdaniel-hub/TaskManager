using Microsoft.EntityFrameworkCore;
using TaskManager.Web.Data;
using TaskManager.Web.Models;

namespace TaskManager.Web.Services;

public class TaskService
{
    private readonly AppDbContext _dbContext;

    public TaskService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        return await _dbContext.Tasks
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TaskItem> CreateAsync(string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A feladat címe nem lehet üres.", nameof(title));
        }

        var item = new TaskItem
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Tasks.Add(item);
        await _dbContext.SaveChangesAsync();
        return item;
    }

    public async Task<bool> ToggleCompletedAsync(int id)
    {
        var item = await _dbContext.Tasks.FindAsync(id);
        if (item is null)
        {
            return false;
        }

        item.IsCompleted = !item.IsCompleted;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _dbContext.Tasks.FindAsync(id);
        if (item is null)
        {
            return false;
        }

        _dbContext.Tasks.Remove(item);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
