using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OdevlendirmeUygulamasi.ViewModels
{
    public class HomeworkCreateViewModel
    {
        [Required(ErrorMessage = "Ödev başlığı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ödev açıklaması zorunludur.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "Ders seçiniz.")]
        public int? CourseId { get; set; }

        [Required(ErrorMessage = "Sınıf seçiniz.")]
        public int? ClassroomId { get; set; }

        public List<SelectListItem> Courses { get; set; }
            = new List<SelectListItem>();

        public List<SelectListItem> Classrooms { get; set; }
            = new List<SelectListItem>();
    }
}
