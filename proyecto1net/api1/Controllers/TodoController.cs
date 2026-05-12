using Microsoft.AspNetCore.Mvc;
using api1;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private static List<TodoItem> _tareas = new();

    [HttpGet]
    public ActionResult<List<TodoItem>> GetAll() => _tareas;

    [HttpPost]
    public IActionResult Create(TodoItem tarea)
    {
        tarea.Id = _tareas.Count + 1;
        _tareas.Add(tarea);
        return Ok(tarea);
    }
}