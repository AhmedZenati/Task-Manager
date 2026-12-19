using TaskManager.DAL;

namespace TaskManager.BLL;

// STRUCTURAL PATTERN: Facade
// The UI talks only to this class. Validation, mapping, sorting and the DAL are hidden behind it.
public class TaskService
{
    private readonly ITaskDal _dal;

    public TaskService() : this(new CachingTaskDal(new TaskDal())) { }

    public TaskService(ITaskDal dal)
    {
        _dal = dal;
    }

    public List<TaskItem> GetAll(ITaskSortStrategy strategy)
    {
        var list = new List<TaskItem>();
        foreach (var e in _dal.GetAll())
            list.Add(ToItem(e));

        return strategy.Sort(list);   // Strategy: the sorting is chosen by the caller
    }

    public (bool Success, string Message) Add(string title, string description, DateTime? dueDate)
    {
        var check = Validate(title);
        if (!check.Success) return check;

        var item = new TaskItem();
        item.Title = title;
        item.Description = description;
        item.DueDate = dueDate;
        _dal.Add(ToEntity(item));

        return (true, "Task added.");
    }

    public (bool Success, string Message) Update(TaskItem item)
    {
        var check = Validate(item.Title);
        if (!check.Success) return check;

        _dal.Update(ToEntity(item));

        return (true, "Task updated.");
    }

    public (bool Success, string Message) Delete(int id)
    {
        _dal.Delete(id);

        return (true, "Task deleted.");
    }

    private (bool Success, string Message) Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return (false, "Title is required.");
        if (title.Trim().Length > 100)
            return (false, "Title must be 100 characters or less.");
        return (true, "");
    }

    // DAL class <-> BLL class
    private TaskItem ToItem(TaskEntity e)
    {
        var item = new TaskItem();
        item.Id = e.Id;
        item.Title = e.Title;
        item.Description = e.Description;
        item.DueDate = e.DueDate;
        item.IsDone = e.IsDone;
        return item;
    }

    private TaskEntity ToEntity(TaskItem item)
    {
        var e = new TaskEntity();
        e.Id = item.Id;
        e.Title = item.Title.Trim();
        e.Description = item.Description.Trim();
        e.DueDate = item.DueDate;
        e.IsDone = item.IsDone;
        return e;
    }
}
