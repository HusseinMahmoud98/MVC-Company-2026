using DataAccess.Models.DepartmentModel;
using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Dtos.EmployeeDtos
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? Age { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Display(Name = "Active")]
        public bool IsActive { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string Gender { get; set; }
        [Display(Name = "Type")]
        public string EmployeeType { get; set; }
        [Display(Name = "Picture")]
        public string? ImageName { get; set; }
        public string? Department { get; set; }
        //[Display(Name = "Picture")]
  
    }
}
