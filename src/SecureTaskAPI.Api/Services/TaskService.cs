using SecureTaskAPI.Api.Models;

namespace SecureTaskAPI.Api.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();

    public List<TaskItem> GetAll()
    {
        return _tasks.ToList();
    }

    public TaskItem Add(TaskItem task)
    {
        _tasks.Add(task);
        return task;
    }


        public TaskItem? GetById(int id)
    {
        return _tasks.FirstOrDefault(task => task.Id == id);
    }


    public TaskItem? Update(int id, TaskItem updatedTask)
{
    var task = GetById(id);

    if (task == null)
    {
        return null;
    }

    task.Title = updatedTask.Title;
    task.Description = updatedTask.Description;
    task.IsCompleted = updatedTask.IsCompleted;

    return task;
}

public bool Delete(int id)
{
    var task = GetById(id);

    if (task == null)
    {
        return false;
    }

    _tasks.Remove(task);

    return true;
}

// public string GenerateInsecureHash(string input)
// {
//     using var md5 = System.Security.Cryptography.MD5.Create();

//     byte[] data = System.Text.Encoding.UTF8.GetBytes(input);

//     byte[] hash = md5.ComputeHash(data);

//     return Convert.ToHexString(hash);
// }
//
}