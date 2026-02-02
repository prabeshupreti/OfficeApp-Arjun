using System.ComponentModel.DataAnnotations;

namespace OfficeApp.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required.")]
        [Display(Name = "Department Name")]
        [MinLength(2, ErrorMessage = "At least 2 characters required.")]
        [MaxLength(55, ErrorMessage = "Department name cannot be more than 55 characters.")]
        public string Name { get; set; }
    }
}
