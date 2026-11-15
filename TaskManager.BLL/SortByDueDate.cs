namespace TaskManager.BLL;

public class SortByDueDate : ITaskSortStrategy
{
    public string Name
    {
        get { return "Due date"; }
    }

    public List<TaskItem> Sort(List<TaskItem> tasks)
    {
        // tasks without a due date go last
        return tasks.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).ToList();
    }
}
