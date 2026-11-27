namespace OdevlendirmeUygulamasi.Models
{
    public class HomeworkAssignment
    {
        public int Id { get; set; }

        public int HomeworkId { get; set; }

        public Homework? Homework { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }

        public bool? IsCompleted { get; set; }

        public string? TeacherComment { get; set; }

        public DateTime? StatusDate { get; set; }
    }
}
