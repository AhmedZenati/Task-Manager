namespace TaskManager.BLL;

public class SortByStatus : ITaskSortStrategy
{
    public string Name
    {
        get { return "Status"; }
    }

    public List<TaskItem> Sort(List<TaskItem> tasks)
    {
        // not done first, then by title
        return tasks.OrderBy(t => t.IsDone).ThenBy(t => t.Title).ToList();
    }
}
