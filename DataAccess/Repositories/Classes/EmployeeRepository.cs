using DataAccess.Data.Contexts;
using DataAccess.Models.DepartmentModel;
using DataAccess.Models.EmployeeModel;
using DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories.Classes
{
    public class EmployeeRepository(AppDbContext _appDbContext) :
        GenericRepository<int, Employee>(_appDbContext), IEmployeeRepository
    {
        //public async Task<IEnumerable<Employee>> GetAllAsync(string? EmployeeSearchName)
        //{
        //    return await _appDbContext.Set<Employee>()
        //        .Where(E => E.IsDeleted == false && E.Name == EmployeeSearchName).ToListAsync();
        //}
    }
}
