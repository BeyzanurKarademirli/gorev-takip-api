using GorevTakipApi.Data;
using GorevTakipApi.Dtos;
using GorevTakipApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GorevTakipApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(AppDbContext db) : ControllerBase
{
    // Listele: GET api/tasks  ya da  GET api/tasks?isDone=false
    [HttpGet]
    public async Task<ActionResult<List<TaskItem>>> GetAll(bool? isDone)
    {
        var query = db.Tasks.AsQueryable();
        if (isDone is not null)
        {
            query = query.Where(t => t.IsDone == isDone);
        }

        var items = await query.OrderBy(t => t.Id).ToListAsync();
        return Ok(items);
    }

    // Tek görev: GET api/tasks/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var item = await db.Tasks.FindAsync(id);
        if (item is null) return NotFound();
        return Ok(item);
    }

    // Ekle: POST api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskCreateDto dto)
    {
        var item = new TaskItem { Title = dto.Title, Description = dto.Description };
        db.Tasks.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    // Güncelle: PUT api/tasks/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
    {
        var item = await db.Tasks.FindAsync(id);
        if (item is null) return NotFound();

        item.Title = dto.Title;
        item.Description = dto.Description;
        item.IsDone = dto.IsDone;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Sil: DELETE api/tasks/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Tasks.FindAsync(id);
        if (item is null) return NotFound();

        db.Tasks.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Tamamla: PATCH api/tasks/5/complete
    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var item = await db.Tasks.FindAsync(id);
        if (item is null) return NotFound();

        item.IsDone = true;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
