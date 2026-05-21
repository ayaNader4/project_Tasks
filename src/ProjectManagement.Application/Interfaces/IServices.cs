using ProjectManagement.Application.Common;
using ProjectManagement.Application.DTOs.Auth;
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.DTOs.Tasks;

namespace ProjectManagement.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
}

public interface IProjectService
{
    Task<ApiResponse<List<ProjectResponse>>> GetAllAsync(Guid userId);
    Task<ApiResponse<ProjectResponse>> GetByIdAsync(Guid id, Guid userId);
    Task<ApiResponse<ProjectResponse>> CreateAsync(CreateProjectRequest request, Guid userId);
    Task<ApiResponse<ProjectResponse>> UpdateAsync(Guid id, UpdateProjectRequest request, Guid userId);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, Guid userId);
}

public interface ITaskService
{
    Task<ApiResponse<List<TaskResponse>>> GetByProjectAsync(Guid projectId, Guid userId);
    Task<ApiResponse<TaskResponse>> CreateAsync(Guid projectId, CreateTaskRequest request, Guid userId);
    Task<ApiResponse<TaskResponse>> UpdateStatusAsync(Guid taskId, UpdateTaskStatusRequest request, Guid userId);
    Task<ApiResponse<bool>> DeleteAsync(Guid taskId, Guid userId);
}
