namespace Tasks.DTO
{
    public class TaskDTO
    {
        public int TaskID { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }    // יכול להיות: Pending, InProgress, Completed
        public string Priority { get; set; }  // יכול להיות: Low, Medium, High
    }
}
