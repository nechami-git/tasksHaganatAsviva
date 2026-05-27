
namespace Tasks.DAL.Interface
{
    public interface ITaskRepository
    {
        List<TaskEntity> GetAllTasksFromDB();
    }
}
