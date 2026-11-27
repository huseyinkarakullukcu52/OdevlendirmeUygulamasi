using System.ComponentModel.DataAnnotations;

namespace OdevlendirmeUygulamasi.ViewModels
{
    public class StudentCreateViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Öğrenci numarası zorunludur.")]
        public string StudentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sınıf seçmelisiniz.")]
        public int? ClassroomId { get; set; }
    }
}
