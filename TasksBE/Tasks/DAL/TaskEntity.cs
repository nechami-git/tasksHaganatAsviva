namespace Tasks.DAL
{
    public class TaskEntity
    {
        public int TaskID { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }    // Pending, InProgress, Completed
        public string Priority { get; set; }  // Low, Medium, High
    }
}
