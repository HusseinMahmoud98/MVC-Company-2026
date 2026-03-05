using DataAccess.Models.DepartmentModel;
using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Dtos.EmployeeDtos
{
    public class UpdateEmployeeDto
    {
        public int Id { get; set; }
        [MaxLength(50, ErrorMessage = "Max length is 50 characters")]
        [MinLength(5, ErrorMessage = "Min length is 5 characters")]
        public string Name { get; set; } = null!;
        [Range(22, 40)]
        public int? Age { get; set; }
        [RegularExpression("^[1-9]{1,3}-[a-zA-Z]{5,10}-[a-zA-Z]{5,10}-[a-zA-Z]{5,10}$",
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
        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }
        public int? DepartmentId { get; set; }
    }
}
