using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Presentation.ViewModels.EmployeeViewModel
{
    public class EmployeeViewModel
    {
        [MaxLength(50, ErrorMessage = "Max length is 50 characters")]
        [MinLength(2, ErrorMessage = "Min length is 2 characters")]
        public string Name { get; set; } = null!;
        [Range(22, 40)]
        public int? Age { get; set; }
        [RegularExpression("^[0-9]{1,3}-[a-zA-Z]{3,20}-[a-zA-Z]{3,20}-[a-zA-Z]{3,20}$",
            ErrorMessage = "Address must be like 123-Street-City-Country")]
        public string? Address { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        [Display(Name = "Hiring Date")]
        public DateOnly HiringDate { get; set; }
        [Required(ErrorMessage = "The Gender field is required")]
        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }
        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }
    }
}
