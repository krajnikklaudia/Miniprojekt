using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZarzadzanieProjektamiAPI.Data;
using ZarzadzanieProjektamiAPI.Models;

namespace ZarzadzanieProjektamiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Tylko zalogowani
    public class ProjectTasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectTasksController(AppDbContext context)
        {
            _context = context;
        }

        // POBIERANIE ZADAŃ (GET)
        // Zwraca zadania, które są przypisane do mnie, LUB są w moich projektach
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectTask>>> GetTasks()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return await _context.ProjectTasks
                .Include(t => t.Project)
                .Where(t => t.AssignedUserId == userId || t.Project.OwnerId == userId)
                .ToListAsync();
        }

        // TWORZENIE ZADANIA (POST)
        [HttpPost]
        public async Task<ActionResult<ProjectTask>> CreateTask(ProjectTask task)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Sprawdzamy, czy projekt, do którego dodajemy zadanie, w ogóle istnieje
            var project = await _context.Projects.FindAsync(task.ProjectId);
            if (project == null)
            {
                return BadRequest("Projekt o podanym ID nie istnieje.");
            }

            // Tylko właściciel projektu może dodawać do niego zadania
            if (project.OwnerId != userId)
            {
                return Forbid();
            }

            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
        }

        // AKTUALIZACJA ZADANIA (PUT) np. zmiana statusu
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, ProjectTask task)
        {
            if (id != task.Id) return BadRequest();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Pobieramy zadanie z bazy, żeby sprawdzić uprawnienia
            var existingTask = await _context.ProjectTasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (existingTask == null) return NotFound();

            // Edytować może Właściciel Projektu LUB Osoba Przypisana do zadania
            if (existingTask.Project.OwnerId != userId && existingTask.AssignedUserId != userId)
            {
                return Forbid();
            }

            existingTask.Title = task.Title;
            existingTask.Status = task.Status;
            existingTask.AssignedUserId = task.AssignedUserId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // USUWANIE ZADANIA (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var task = await _context.ProjectTasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();

            // Tylko właściciel projektu może usuwać zadania
            if (task.Project.OwnerId != userId)
            {
                return Forbid();
            }

            _context.ProjectTasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}