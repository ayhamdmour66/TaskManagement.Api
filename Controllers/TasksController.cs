using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs.Tasks;
using TaskManagement.Api.Helpers;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;
    public TasksController(ITaskService tasks) => _tasks = tasks;

    [HttpGet("GetByCriteria")]
    public async Task<ActionResult<List<TaskDto>>> GetByCriteria([FromQuery] TaskFilterDto filter)
        => Ok(await _tasks.GetByCriteriaAsync(User.GetUserId(), filter));

    [HttpGet("GetById/{id:long}")]
    public async Task<ActionResult<TaskDto>> GetById(long id)
        => Map(await _tasks.GetByIdAsync(User.GetUserId(), id));

    [HttpPost("Add")]
    public async Task<ActionResult<TaskDto>> Add(TaskAddDto dto)
        => Map(await _tasks.AddAsync(User.GetUserId(), dto));

    [HttpPut("Update")]
    public async Task<ActionResult<TaskDto>> Update(TaskUpdateDto dto)
        => Map(await _tasks.UpdateAsync(User.GetUserId(), dto));

    [HttpDelete("Delete/{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _tasks.DeleteAsync(User.GetUserId(), id);
        return result.Kind switch
        {
            ResultKind.Ok => NoContent(),
            ResultKind.NotFound => NotFound(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }

    private ActionResult<T> Map<T>(ServiceResult<T> result) => result.Kind switch
    {
        ResultKind.Ok => Ok(result.Data),
        ResultKind.NotFound => NotFound(new { error = result.Error }),
        _ => BadRequest(new { error = result.Error })
    };
}
