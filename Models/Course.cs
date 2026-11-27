namespace OdevlendirmeUygulamasi.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<TeacherCourse> TeacherCourses { get; set; }
            = new List<TeacherCourse>();

        public ICollection<Homework> Homeworks { get; set; }
            = new List<Homework>();
    }
}
