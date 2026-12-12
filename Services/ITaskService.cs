using TaskManagement.Api.DTOs.Tasks;
using TaskManagement.Api.Helpers;

namespace TaskManagement.Api.Services;

public interface ITaskService
{
    Task<List<TaskDto>> GetByCriteriaAsync(long userId, TaskFilterDto filter);
    Task<ServiceResult<TaskDto>> GetByIdAsync(long userId, long id);
    Task<ServiceResult<TaskDto>> AddAsync(long userId, TaskAddDto dto);
    Task<ServiceResult<TaskDto>> UpdateAsync(long userId, TaskUpdateDto dto);
    Task<ServiceResult<bool>> DeleteAsync(long userId, long id);
}
