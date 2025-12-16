namespace Journal.Models
{
    public class ClassJournal
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StudentName { get; set; }
        public string Subject { get; set; }
        public int Grade { get; set; }
        public DateTime LessonDate { get; set; } = DateTime.Now;
        public string TeacherName { get; set; }
    }
}
