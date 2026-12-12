namespace TaskManagement.Api.Models;

// Named TaskItem to avoid clashing with System.Threading.Tasks.Task (table is still "Tasks").
public class TaskItem
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public long StatusId { get; set; }
    public long UserId { get; set; }

    public Lookup Status { get; set; } = null!;
    public User User { get; set; } = null!;
}
