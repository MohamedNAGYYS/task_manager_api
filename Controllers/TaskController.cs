using TaskManagerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        // private static List<TaskItem> tasks = new List<TaskItem>();


        private readonly AppDbContext _context;
        public TasksController(AppDbContext context)
        {
            _context=context;
        
        }
      
      
        // Get all tasks
        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _context.Tasks.ToList();
            var response = tasks.Select (t => new TaskResponseDto
            {
                Id=t.Id,
                Title=t.Title,
                Description=t.Description,
                IsCompleted=t.IsCompleted
            }).ToList();
            return Ok(response);
        }        


        // Create
        [HttpPost]
        public IActionResult Create([FromBody] CreateTaskDto dto)
        {

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted  
            };
            _context.Tasks.Add(task);
            _context.SaveChanges();
            var response = new TaskResponseDto
            {
                Id=task.Id,
                Title=task.Title,
                Description=task.Description,
                IsCompleted=task.IsCompleted
            };
            return CreatedAtAction(nameof(GetAll), new {id=response.Id}, response);
        }


        // Get task by id
        [HttpGet("{id}")]
        public IActionResult GetTask(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.Id == id);
            if (task != null)
            {
                var response = new TaskResponseDto
                {
                    Id=task.Id,
                    Title=task.Title,
                    Description=task.Description,
                    IsCompleted=task.IsCompleted
                };
                return Ok(response);
            }
            return NotFound();
        }


        // Update task by id
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTaskDto dto)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.Id==id);
            if (task != null)
            {
                // task.Title = updatedTask.Title;
                // task.Description = updatedTask.Description;
                // task.IsCompleted = updatedTask.IsCompleted;
                task.Title=dto.Title;
                task.Description=dto.Description;
                task.IsCompleted=dto.IsCompleted;
                _context.SaveChanges();
                return NoContent();
            }
            return NotFound();  
        }


        // Delete task by id
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.Id==id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
                return NoContent();                
            }
            return NotFound();
        }

    }


}