using DataAccess.Models.DepartmentModel;
using DataAccess.Models.EmployeeModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);
        Task<IEnumerable<Employee>> GetAllAsync(bool WithTracking = false);

        Task<IEnumerable<TResult>> GetAllAsync<TResult>(Expression<Func<Employee, TResult>> Selector);
        Task<IEnumerable<Employee>> GetAllAsync(Expression<Func<Employee, bool>> predicate);
        Task<Employee?> GetByIdAsync(int id);
        void Remove(Employee employee);
        void Update(Employee employee);
    }
}
