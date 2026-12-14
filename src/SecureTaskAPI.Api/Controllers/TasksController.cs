using Microsoft.AspNetCore.Mvc;
using SecureTaskAPI.Api.Models;
using SecureTaskAPI.Api.Services;

namespace SecureTaskAPI.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpPost]
public IActionResult Add(TaskItem task)
{
    if (task.Id <= 0)
    {
        return BadRequest("Id must be greater than zero.");
    }

    if (_taskService.GetById(task.Id) != null)
    {
        return Conflict("Task ID already exists.");
    }

    return Ok(_taskService.Add(task));
}

    [HttpGet("{id}")]
public IActionResult GetById(int id)
{
    var task = _taskService.GetById(id);

    if (task == null)
    {
        return NotFound();
    }

    return Ok(task);
}

[HttpPut("{id}")]
public IActionResult Update(int id, TaskItem updatedTask)
{
    var task = _taskService.Update(id, updatedTask);

    if (task == null)
    {
        return NotFound();
    }

    return Ok(task);
}

[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    var deleted = _taskService.Delete(id);

    if (!deleted)
    {
        return NotFound();
    }

    return NoContent();
}


}