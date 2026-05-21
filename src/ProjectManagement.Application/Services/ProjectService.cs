using ProjectManagement.Application.Common;
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ProjectService(IProjectRepository projectRepository) : IProjectService
{
    public async Task<ApiResponse<List<ProjectResponse>>> GetAllAsync(Guid userId)
    {
        var projects = await projectRepository.GetAllByUserIdAsync(userId);
        var result = projects.Select(Map).ToList();
        return ApiResponse<List<ProjectResponse>>.Ok(result);
    }

    public async Task<ApiResponse<ProjectResponse>> GetByIdAsync(Guid id, Guid userId)
    {
        var project = await projectRepository.GetByIdAsync(id, userId);
        if (project == null) return ApiResponse<ProjectResponse>.Fail("Project not found.");
        return ApiResponse<ProjectResponse>.Ok(Map(project));
    }

    public async Task<ApiResponse<ProjectResponse>> CreateAsync(CreateProjectRequest request, Guid userId)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            UserId = userId
        };

        await projectRepository.AddAsync(project);
        await projectRepository.SaveChangesAsync();

        return ApiResponse<ProjectResponse>.Ok(Map(project), "Project created.");
    }

    public async Task<ApiResponse<ProjectResponse>> UpdateAsync(Guid id, UpdateProjectRequest request, Guid userId)
    {
        var project = await projectRepository.GetByIdAsync(id, userId);
        if (project == null) return ApiResponse<ProjectResponse>.Fail("Project not found.");

        project.Name = request.Name;
        project.Description = request.Description;

        await projectRepository.UpdateAsync(project);
        await projectRepository.SaveChangesAsync();

        return ApiResponse<ProjectResponse>.Ok(Map(project), "Project updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, Guid userId)
    {
        var project = await projectRepository.GetByIdAsync(id, userId);
        if (project == null) return ApiResponse<bool>.Fail("Project not found.");

        await projectRepository.DeleteAsync(project);
        await projectRepository.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Project deleted.");
    }

    private static ProjectResponse Map(Project p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        CreatedAt = p.CreatedAt
    };
}
