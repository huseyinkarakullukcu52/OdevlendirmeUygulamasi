namespace OdevlendirmeUygulamasi.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public string StudentNumber { get; set; } = string.Empty;

        public int ClassroomId { get; set; }

        public Classroom? Classroom { get; set; }

        public ICollection<HomeworkAssignment> HomeworkAssignments { get; set; }
            = new List<HomeworkAssignment>();
    }
}
