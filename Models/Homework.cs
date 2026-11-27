namespace OdevlendirmeUygulamasi.Models
{
    public class Homework
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime AssignedDate { get; set; }

        public DateTime DueDate { get; set; }

        public int TeacherId { get; set; }

        public Teacher? Teacher { get; set; }

        public int CourseId { get; set; }

        public Course? Course { get; set; }

        public int ClassroomId { get; set; }

        public Classroom? Classroom { get; set; }

        public ICollection<HomeworkAssignment> HomeworkAssignments { get; set; }
            = new List<HomeworkAssignment>();
    }
}
