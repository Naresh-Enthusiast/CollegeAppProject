using System.ComponentModel.DataAnnotations;
using CollegeApp.Validators;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CollegeApp.Models
{
    public class StudentDTO
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "StudentName is required")]
        [StringLength(30)]
        public string StudentName { get; set; } =string.Empty;
        [EmailAddress(ErrorMessage = "Please Enter a valid email address")]
        public string Email { get; set; } = string.Empty;
        //[Range(10, 20)]
        //public int Age { get; set; }
        [Required]
        public string Address { get; set; } = string.Empty;
        [DateCheck]
        public DateTime AdmissionDate { get; set; }

        //public string Password { get; set; }
        //[Compare(nameof(Password))]
        //public string ConfirmPassword { get; set; }

    }   
}
