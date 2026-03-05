using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Dtos.DepartmentDtos
{
    public class CreateDepartmentDto
    {
        [Required(ErrorMessage = "The name field is required!")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "The code field is required!")]
        [Range(100, int.MaxValue)]
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly CreatedOn { get; set; }
    }
}
