using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs.Tasks;

public class TaskUpdateDto : TaskAddDto
{
    [Required]
    public long Id { get; set; }
}
