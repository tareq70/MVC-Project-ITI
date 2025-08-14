using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ITIG3.Models.View_Models
{
    public class PatientVM
    {
        [DisplayName("National ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Must be have value")]
        [StringLength(100, ErrorMessage = "Name Must be less than 100 char")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Address Must be have value")]
        public string Address { get; set; } = default!;

        [Range(1, 120, ErrorMessage = "Age must be between 1 to 120")]
        public int Age { get; set; }
    }
}
