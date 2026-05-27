using Tasks.DTO;

namespace Tasks.BLL.Interface
{
    public interface ITaskBLL
    {
        (List<TaskDTO> tasks, long serverTime) GetActiveTasks(); // עבור מצב 'all'
        (List<TaskDTO> tasks, int totalCount, long serverTime) GetActiveTasksPaged(int page, int pageSize);// עבור מצב 'lazy'

    }
}
