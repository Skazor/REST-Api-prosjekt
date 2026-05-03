using Microsoft.AspNetCore.Mvc;
using MittRestApi.Api.Model;
using MittRestApi.Api.Services;

namespace MittRestApi.Api.Controllers;

[ApiController]
[Route("/[controller]")]
public class TaskController(TaskContext context, ILogger<TaskController> logger) : ControllerBase
{
    // GET /task - Hent alle tasks
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var tasks = await context.GetAllTasksAsync();
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }

    // GET /task/{id} - Hent en task
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var task = await context.GetTaskByIdAsync(id);
            return task != null ? Ok(task) : NotFound($"Task med id {id} ble ikke funnet.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }

    // POST /task - Oppret ny task
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskDto dto)
    {
        // Validering
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title kan ikke være tom.");

        if (dto.Title.Length > 100)
            return BadRequest("Title kan ikke være lengre enn 100 tegn.");

        if (dto.DueDate < DateTime.Now.Date)
            return BadRequest("DueDate kan ikke være i fortiden.");

        try
        {
            var newTask = await context.AddTaskAsync(dto.Title, dto.Description ?? "", dto.DueDate);
            return Created($"/task/{newTask.Id}", newTask);
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }

    // PATCH /task/complete/{id} - Marker som ferdig
    [HttpPatch("complete/{id}")]
    public async Task<IActionResult> Complete(int id)
    {
        try
        {
            var task = await context.CompleteTaskAsync(id);
            return task != null ? Ok(task) : NotFound($"Task med id {id} ble ikke funnet.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }

    // DELETE /task/{id} - Slett task
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await context.DeleteTaskAsync(id);
            return success ? NoContent() : NotFound($"Task med id {id} ble ikke funnet.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }
}

// DTO for å motta data fra POST-forespørsler
public class TaskDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
}