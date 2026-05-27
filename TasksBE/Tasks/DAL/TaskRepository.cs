using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Tasks.DAL.Interface;
using Bogus;

namespace Tasks.DAL
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";
        private const string CacheKey = "all_tasks";
        private readonly IMemoryCache _cache;

        public TaskRepository(IMemoryCache cache)
        {
            _cache = cache;
        }

        public List<TaskEntity> GetAllTasksFromDB()
        {
            if (_cache.TryGetValue(CacheKey, out List<TaskEntity>? cached))
                return cached!;

            List<TaskEntity> tasks;

            if (!File.Exists(_filePath))
            {
                tasks = Generate5000Tasks();
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(_filePath, JsonSerializer.Serialize(tasks, options));
            }
            else
            {
                tasks = JsonSerializer.Deserialize<List<TaskEntity>>(File.ReadAllText(_filePath))
                        ?? new List<TaskEntity>();
            }

            _cache.Set(CacheKey, tasks);
            return tasks;
        }


        private List<TaskEntity> Generate5000Tasks()
        {
            var taskFaker = new Faker<TaskEntity>("en")
                .RuleFor(t => t.TaskID, (f, t) => {
                    return 0; 
                })
                .RuleFor(t => t.Title, f => f.PickRandom(new[] {
            "בדיקת איכות שפכים", "ניטור פליטות ארובה", "בחינת היתר רעלים",
            "בדיקת ירי ביונים", "פיקוח על הטמנת פסולת", "מדביר באיוד"
                }) + $" (מזהה פנימי: {f.Random.Number(100, 999)})")
                .RuleFor(t => t.Status, f => f.PickRandom("Pending", "InProgress", "Completed"))
                .RuleFor(t => t.Priority, f => f.PickRandom("Low", "Medium", "High"));

            var tasks = taskFaker.Generate(5000);

            for (int i = 0; i < tasks.Count; i++)
            {
                tasks[i].TaskID = i + 1;
            }

            return tasks;
        }
    }
}