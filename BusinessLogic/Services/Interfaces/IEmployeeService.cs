using BusinessLogic.Dtos.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.Interfaces
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync(string? EmployeeSearchName);
        public Task<EmployeeDetailsDto?> GetEmployeeById(int id);
        public int CreateEmployee(CreateEmployeeDto createEmployeeDto);
        public int UpdateEmployee(UpdateEmployeeDto updateEmployeeDto);
        public Task<bool> DeleteEmployeeAsync(int id);
    }
}
