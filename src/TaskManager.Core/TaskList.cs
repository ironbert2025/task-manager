namespace TaskManager.Core;

public class TaskItem(int id, string text)
{
    public int Id { get; } = id;
    public string Text { get; } = text;
    public bool IsCompleted { get; set; }
}

public enum TaskFilter { All, Pending, Completed }

public class TaskList
{
    private readonly List<TaskItem> _tasks = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> All => _tasks;
    public int PendingCount => _tasks.Count(t => !t.IsCompleted);

    public bool Add(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        _tasks.Add(new TaskItem(_nextId++, text.Trim()));
        return true;
    }

    public void Delete(int id) => _tasks.RemoveAll(t => t.Id == id);

    public IEnumerable<TaskItem> Filter(TaskFilter filter) => filter switch
    {
        TaskFilter.Pending => _tasks.Where(t => !t.IsCompleted),
        TaskFilter.Completed => _tasks.Where(t => t.IsCompleted),
        _ => _tasks
    };
}
