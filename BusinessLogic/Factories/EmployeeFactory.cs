using BusinessLogic.Dtos.EmployeeDtos;
using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Factories
{
    public static class EmployeeFactory
    {
        public static EmployeeDto ToEmployeeDto(this Employee employee)
        {
            return new EmployeeDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Email = employee.Email,
                IsActive = employee.IsActive,
                Salary = employee.Salary,
                EmployeeType = employee.EmployeeType.ToString(),
                Gender = employee.Gender.ToString()
            };
        }

        public static EmployeeDetailsDto ToEmployeeDetailsDto(this Employee employee)
        {
            return new EmployeeDetailsDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                Address = employee.Address,
                IsActive = employee.IsActive,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                HiringDate = DateOnly.FromDateTime(employee.HiringDate),
                Gender = employee.Gender.ToString(),
                EmployeeType = employee.EmployeeType.ToString(),
                CreatedBy = employee.CreatedBy,
                CreatedOn = employee.CreatedOn.HasValue ? (employee.CreatedOn.Value) : default,
                LastModifiedBy = employee.LastModifiedBy,
                LastModifiedOn = employee.LastModifiedOn.HasValue? (employee.LastModifiedOn.Value) : default
            };
        }

        public static Employee ToEntity(this CreateEmployeeDto createEmployeeDto)
        {
            return new Employee()
            {
                //Name = createEmployeeDto.Name,
                //Age = createEmployeeDto.Age,
                //Address = createEmployeeDto.Address,
                //IsActive = createEmployeeDto.IsActive,
                //Salary = createEmployeeDto.Salary,
                //Email = createEmployeeDto.Email,
                //PhoneNumber = createEmployeeDto.PhoneNumber,
                //HiringDate = createEmployeeDto.HiringDate.ToDateTime(new TimeOnly()),
                //Gender = createEmployeeDto.Gender,
                //EmployeeType = createEmployeeDto.EmployeeType,
                //CreatedBy = createEmployeeDto.CreatedBy,
                //LastModifiedBy = createEmployeeDto.LastModifiedBy
            };
        }

        public static Employee ToEntity(this UpdateEmployeeDto updateEmployeeDto)
        {
            return new Employee()
            {
                //Name = updateEmployeeDto.Name,
                //Age = updateEmployeeDto.Age,
                //Address = updateEmployeeDto.Address,
                //IsActive = updateEmployeeDto.IsActive,
                //Salary = updateEmployeeDto.Salary,
                //Email = updateEmployeeDto.Email,
                //PhoneNumber = updateEmployeeDto.PhoneNumber,
                //HiringDate = updateEmployeeDto.HiringDate.ToDateTime(new TimeOnly()),
                //Gender = updateEmployeeDto.Gender,
                //EmployeeType = updateEmployeeDto.EmployeeType,
                //CreatedBy = updateEmployeeDto.CreatedBy,
                //LastModifiedBy = updateEmployeeDto.LastModifiedBy
            };
        }
    }
}
