using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Tasks.BLL.Interface;
using Tasks.DAL;
using Tasks.DAL.Interface;
using Tasks.DTO;

namespace Tasks.BLL
{
    public class TaskBLL : ITaskBLL
    {
        private readonly ITaskRepository _repository;

        public TaskBLL(ITaskRepository repository)
        {
            _repository = repository;
        }

        public (List<TaskDTO> tasks, long serverTime) GetActiveTasks()
        {
            Stopwatch sw = Stopwatch.StartNew();

            List<TaskEntity> allEntities = _repository.GetAllTasksFromDB();

            var tasksDTO = allEntities
                .Where(t => t.Status == "Pending" || t.Status == "InProgress")
                .Select(t => new TaskDTO
                {
                    TaskID = t.TaskID,
                    Title = t.Title,
                    Status = t.Status,
                    Priority = t.Priority
                })
                .ToList();

            sw.Stop();
            return (tasksDTO, sw.ElapsedMilliseconds);
        }

        public (List<TaskDTO> tasks, int totalCount, long serverTime) GetActiveTasksPaged(int page, int pageSize)
        {
            Stopwatch sw = Stopwatch.StartNew();

            var allEntities = _repository.GetAllTasksFromDB();

            var query = allEntities.Where(t => t.Status == "Pending" || t.Status == "InProgress");

            int totalCount = query.Count();

            var pagedEntities = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var tasksDTO = pagedEntities.Select(t => new TaskDTO
            {
                TaskID = t.TaskID,
                Title = t.Title,
                Status = t.Status,
                Priority = t.Priority
            }).ToList();

            sw.Stop();

            return (tasksDTO, totalCount, sw.ElapsedMilliseconds);
        }
    }
}