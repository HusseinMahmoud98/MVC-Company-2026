using DataAccess.Models.Shared.Classes;
using DataAccess.Models.EmployeeModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.DepartmentModel
{
    public class Department : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }

        #region Employee-Department Relationship
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
        #endregion
    }
}
