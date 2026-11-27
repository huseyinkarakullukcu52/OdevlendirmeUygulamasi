namespace OdevlendirmeUygulamasi.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public ICollection<TeacherCourse> TeacherCourses { get; set; }
            = new List<TeacherCourse>();

        public ICollection<Homework> Homeworks { get; set; }
            = new List<Homework>();
    }
}
