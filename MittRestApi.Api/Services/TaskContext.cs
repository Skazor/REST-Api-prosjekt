using Microsoft.EntityFrameworkCore;
using MittRestApi.Api.Model;

namespace MittRestApi.Api.Services;

public class TaskContext(DbContextOptions<TaskContext> options) : DbContext(options)
{
    public DbSet<UserTask> Tasks { get; set; }

    public async Task<IEnumerable<UserTask>> GetAllTasksAsync()
    {
        return await Tasks.ToListAsync();
    }

    public async Task<UserTask?> GetTaskByIdAsync(int id)
    {
        return await Tasks.FindAsync(id);
    }

    public async Task<UserTask> AddTaskAsync(string title, string description, DateTime dueDate)
    {
        var newTask = new UserTask
        {
            Title = title,
            Description = description,
            DueDate = dueDate,
            IsCompleted = false
        };
        await Tasks.AddAsync(newTask);
        await SaveChangesAsync();
        return newTask;
    }

    public async Task<UserTask?> CompleteTaskAsync(int id)
    {
        var task = await GetTaskByIdAsync(id);
        if (task != null)
        {
            task.IsCompleted = true;
            await SaveChangesAsync();
        }
        return task;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await GetTaskByIdAsync(id);
        if (task == null) return false;
        Tasks.Remove(task);
        await SaveChangesAsync();
        return true;
    }
}