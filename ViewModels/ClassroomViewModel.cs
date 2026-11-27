using System.ComponentModel.DataAnnotations;

namespace OdevlendirmeUygulamasi.ViewModels
{
    public class ClassroomViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sınıf adı zorunludur.")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sınıf seviyesi zorunludur.")]
        [Range(1, 12, ErrorMessage = "Sınıf seviyesi 1 ile 12 arasında olmalıdır.")]
        public int Grade { get; set; }
    }
}
