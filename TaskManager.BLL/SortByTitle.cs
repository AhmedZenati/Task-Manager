namespace TaskManager.BLL;

public class SortByTitle : ITaskSortStrategy
{
    public string Name
    {
        get { return "Title"; }
    }

    public List<TaskItem> Sort(List<TaskItem> tasks)
    {
        return tasks.OrderBy(t => t.Title).ToList();
    }
}
