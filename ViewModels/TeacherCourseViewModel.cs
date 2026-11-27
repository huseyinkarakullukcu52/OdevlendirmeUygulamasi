using Microsoft.AspNetCore.Mvc.Rendering;

namespace OdevlendirmeUygulamasi.ViewModels
{
    public class TeacherCourseViewModel
    {
        public int TeacherId { get; set; }

        public List<SelectListItem> Teachers { get; set; }
            = new List<SelectListItem>();

        public List<CourseOptionViewModel> Courses { get; set; }
            = new List<CourseOptionViewModel>();

        public List<int> SelectedCourseIds { get; set; }
            = new List<int>();
    }

    public class CourseOptionViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }
}

