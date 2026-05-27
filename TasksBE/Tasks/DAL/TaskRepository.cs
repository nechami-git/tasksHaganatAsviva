using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Tasks.DAL.Interface;
using Bogus;

namespace Tasks.DAL
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";

        public List<TaskEntity> GetAllTasksFromDB()
        {
            if (!File.Exists(_filePath))
            {
                var initialTasks = Generate5000Tasks();

                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(initialTasks, options);

                File.WriteAllText(_filePath, jsonString);

                return initialTasks;
            }

            string existingJsonString = File.ReadAllText(_filePath);

            var tasksFromFile = JsonSerializer.Deserialize<List<TaskEntity>>(existingJsonString);

            return tasksFromFile ?? new List<TaskEntity>();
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