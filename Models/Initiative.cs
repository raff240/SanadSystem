using System.ComponentModel.DataAnnotations;

namespace SanadSystem.Models
{
    public class Initiative
    {
        public int Id { get; set; }

        [Display(Name = "العنوان")]
        public string? Title { get; set; }

        [Display(Name = "الوصف")]
        public string? Description { get; set; }

[DataType(DataType.Date)]
        [Display(Name = "التاريخ")]
       
        public DateTime Date { get; set; }
        public bool IsUrgent { get; set; }
    }
}