using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Tasks.BLL.Interface;
using Tasks.DTO;

namespace Tasks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskBLL _taskBLL;

        public TasksController(ITaskBLL taskBLL)
        {
            _taskBLL = taskBLL;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var result = _taskBLL.GetActiveTasks();

            return Ok(new
            {
                tasks = result.tasks,
                serverTime = result.serverTime
            });
        }

        // GET: api/tasks/paged?page=1&pageSize=20
        [HttpGet("paged")]
        public IActionResult GetPaged(int page = 1, int pageSize = 20)
        {
            var result = _taskBLL.GetActiveTasksPaged(page, pageSize);

            return Ok(new
            {
                tasks = result.tasks,
                totalCount = result.totalCount,
                serverTime = result.serverTime 
            });
        }
    }
}