namespace TaskManager.BLL;

// BEHAVIORAL PATTERN: Strategy (the strategy interface)
public interface ITaskSortStrategy
{
    string Name { get; }
    List<TaskItem> Sort(List<TaskItem> tasks);
}
