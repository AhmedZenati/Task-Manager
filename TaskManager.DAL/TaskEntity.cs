namespace TaskManager.DAL;

// Row of the Tasks table. Only the BLL knows this class.
public class TaskEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime? DueDate { get; set; }
    public bool IsDone { get; set; }
}
