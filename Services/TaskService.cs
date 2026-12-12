using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs.Tasks;
using TaskManagement.Api.Helpers;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public class TaskService : ITaskService
{
    private const string OtherUserError = "Task is assigned to another user.";
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db) => _db = db;

    public async Task<List<TaskDto>> GetByCriteriaAsync(long userId, TaskFilterDto filter)
    {
        var query = _db.Tasks.AsNoTracking().Include(t => t.Status).Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(t => t.Title.Contains(filter.Title));
        if (filter.StatusId.HasValue)
            query = query.Where(t => t.StatusId == filter.StatusId.Value);

        return await query.OrderBy(t => t.FromDate).Select(t => ToDto(t)).ToListAsync();
    }

    public async Task<ServiceResult<TaskDto>> GetByIdAsync(long userId, long id)
    {
        var task = await _db.Tasks.AsNoTracking().Include(t => t.Status).FirstOrDefaultAsync(t => t.Id == id);
        if (task is null) return ServiceResult<TaskDto>.NotFound("Task not found.");
        if (task.UserId != userId) return ServiceResult<TaskDto>.BadRequest(OtherUserError);
        return ServiceResult<TaskDto>.Ok(ToDto(task));
    }

    public async Task<ServiceResult<TaskDto>> AddAsync(long userId, TaskAddDto dto)
    {
        var error = await ValidateAsync(dto);
        if (error is not null) return ServiceResult<TaskDto>.BadRequest(error);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            FromDate = dto.FromDate,
            ToDate = dto.ToDate,
            StatusId = dto.StatusId,
            UserId = userId
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Status).LoadAsync();
        return ServiceResult<TaskDto>.Ok(ToDto(task));
    }

    public async Task<ServiceResult<TaskDto>> UpdateAsync(long userId, TaskUpdateDto dto)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == dto.Id);
        if (task is null) return ServiceResult<TaskDto>.NotFound("Task not found.");
        if (task.UserId != userId) return ServiceResult<TaskDto>.BadRequest(OtherUserError);

        var error = await ValidateAsync(dto);
        if (error is not null) return ServiceResult<TaskDto>.BadRequest(error);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description;
        task.FromDate = dto.FromDate;
        task.ToDate = dto.ToDate;
        task.StatusId = dto.StatusId;
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Status).LoadAsync();
        return ServiceResult<TaskDto>.Ok(ToDto(task));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(long userId, long id)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null) return ServiceResult<bool>.NotFound("Task not found.");
        if (task.UserId != userId) return ServiceResult<bool>.BadRequest(OtherUserError);

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    private async Task<string?> ValidateAsync(TaskAddDto dto)
    {
        if (dto.FromDate > dto.ToDate)
            return "FromDate must be less than or equal to ToDate.";

        // Valid statuses: Lookups with MajorCode 1 and MinorCode > 0 (MinorCode 0 is the category header)
        var validStatus = await _db.Lookups.AnyAsync(l => l.Id == dto.StatusId && l.MajorCode == 1 && l.MinorCode > 0);
        return validStatus ? null : "Invalid StatusId.";
    }

    private static TaskDto ToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        FromDate = t.FromDate,
        ToDate = t.ToDate,
        StatusId = t.StatusId,
        StatusName = t.Status.Name
    };
}
