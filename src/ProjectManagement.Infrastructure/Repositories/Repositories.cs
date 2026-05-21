using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(Guid id) =>
        db.Users.FindAsync(id).AsTask();

    public async Task AddAsync(User user) => await db.Users.AddAsync(user);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public class ProjectRepository(AppDbContext db) : IProjectRepository
{
    public Task<List<Project>> GetAllByUserIdAsync(Guid userId) =>
        db.Projects.Where(p => p.UserId == userId).ToListAsync();

    public Task<Project?> GetByIdAsync(Guid id, Guid userId) =>
        db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

    public async Task AddAsync(Project project) => await db.Projects.AddAsync(project);
    public Task UpdateAsync(Project project) { db.Projects.Update(project); return Task.CompletedTask; }
    public Task DeleteAsync(Project project) { db.Projects.Remove(project); return Task.CompletedTask; }
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<List<TaskItem>> GetByProjectIdAsync(Guid projectId) =>
    db.Tasks.Include(t => t.Project)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

    public Task<TaskItem?> GetByIdAsync(Guid id) =>
    db.Tasks.Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
    public async Task AddAsync(TaskItem task) => await db.Tasks.AddAsync(task);
    public Task UpdateAsync(TaskItem task) { db.Tasks.Update(task); return Task.CompletedTask; }
    public Task DeleteAsync(TaskItem task) { db.Tasks.Remove(task); return Task.CompletedTask; }
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
