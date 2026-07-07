using System.ComponentModel.DataAnnotations;

namespace SanadSystem.Models
{
    public class Volunteer
    {
        public int Id { get; set; }

        [Display(Name = "الاسم")]
        public string? Name { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }
    }
}