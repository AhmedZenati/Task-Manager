namespace TaskManager.DAL;

// STRUCTURAL PATTERN: Proxy (Subject interface)
public interface ITaskDal
{
    List<TaskEntity> GetAll();
    void Add(TaskEntity t);
    void Update(TaskEntity t);
    void Delete(int id);
}
