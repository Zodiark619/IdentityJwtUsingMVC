using blablazorDataAccess.Data;
using blablazorModels.Project1TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace blablablazorAPI.Controllers.Project1TaskManagement
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public TasksController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET ALL TASKS
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            //var tasks = await _dbContext.Tasks
            //    .Where(t => t.UserId == int.Parse(userId!))
            //    .ToListAsync();
            var tasks = await _dbContext.Tasks
    .Where(t =>   t.UserId == int.Parse(userId!))
    .Select(t => new TaskResponseDto
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        IsCompleted = t.IsCompleted
    })
    .ToListAsync();
            return Ok(tasks);
        }

        // GET TASK BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            //var task = await _dbContext.Tasks
            //    .FirstOrDefaultAsync(t =>
            //        t.Id == id &&
            //        t.UserId == int.Parse(userId!));
            var task = await _dbContext.Tasks
    .Where(t => t.Id == id && t.UserId == int.Parse(userId!))
    .Select(t => new TaskResponseDto
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        IsCompleted = t.IsCompleted
    })
    .FirstOrDefaultAsync();

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        // CREATE TASK
        //[HttpPost]
        //public async Task<IActionResult> CreateTask(
        //    TaskItem task)
        //{
        //    var userId = User.FindFirstValue(
        //        ClaimTypes.NameIdentifier);

        //    task.UserId = int.Parse(userId!);

        //    _dbContext.Tasks.Add(task);

        //    await _dbContext.SaveChangesAsync();

        //    return Ok(task);
        //}
        [HttpPost]
        public async Task<IActionResult> CreateTask(
    CreateTaskDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                UserId = int.Parse(userId!)
            };

            _dbContext.Tasks.Add(task);

            await _dbContext.SaveChangesAsync();

            return Ok(task);
        }
        // UPDATE TASK
        //[HttpPut("{id}")]
        //public async Task<IActionResult> UpdateTask(
        //    int id,
        //    TaskItem updatedTask)
        //{
        //    var userId = User.FindFirstValue(
        //        ClaimTypes.NameIdentifier);

        //    var task = await _dbContext.Tasks
        //        .FirstOrDefaultAsync(t =>
        //            t.Id == id &&
        //            t.UserId == int.Parse(userId!));

        //    if (task == null)
        //    {
        //        return NotFound();
        //    }

        //    task.Title = updatedTask.Title;
        //    task.Description = updatedTask.Description;
        //    task.IsCompleted = updatedTask.IsCompleted;

        //    await _dbContext.SaveChangesAsync();

        //    return Ok(task);
        //}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(
    int id,
    UpdateTaskDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var task = await _dbContext.Tasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == int.Parse(userId!));

            if (task == null)
            {
                return NotFound();
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;

            await _dbContext.SaveChangesAsync();

            return Ok(task);
        }
        // DELETE TASK
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var task = await _dbContext.Tasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == int.Parse(userId!));

            if (task == null)
            {
                return NotFound();
            }

            _dbContext.Tasks.Remove(task);

            await _dbContext.SaveChangesAsync();

            return Ok("Task deleted");
        }
    }
}
