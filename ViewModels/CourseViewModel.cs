using System.ComponentModel.DataAnnotations;

namespace OdevlendirmeUygulamasi.ViewModels
{
    public class CourseViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Ders adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
    }
}
