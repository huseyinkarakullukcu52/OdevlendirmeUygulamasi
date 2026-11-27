namespace OdevlendirmeUygulamasi.Models
{
    public class Classroom
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Grade { get; set; }

        public ICollection<Student> Students { get; set; }
            = new List<Student>();
        public ICollection<Homework> Homeworks { get; set; }
    = new List<Homework>();
    }
}
