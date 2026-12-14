namespace TaskManager.DAL;

// STRUCTURAL PATTERN: Proxy (Caching Proxy)
// Caches GetAll() results in memory and clears the cache on Add, Update, or Delete.
public class CachingTaskDal : ITaskDal
{
    private readonly ITaskDal _inner;
    private List<TaskEntity>? _cache;

    public CachingTaskDal(ITaskDal inner)
    {
        _inner = inner;
    }

    public List<TaskEntity> GetAll()
    {
        if (_cache == null)
            _cache = _inner.GetAll();

        return new List<TaskEntity>(_cache);
    }

    public void Add(TaskEntity t)
    {
        _inner.Add(t);
        _cache = null;
    }

    public void Update(TaskEntity t)
    {
        _inner.Update(t);
        _cache = null;
    }

    public void Delete(int id)
    {
        _inner.Delete(id);
        _cache = null;
    }
}
