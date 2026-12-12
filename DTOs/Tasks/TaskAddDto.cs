using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs.Tasks;

public class TaskAddDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }

    [Required]
    public long StatusId { get; set; }
}
