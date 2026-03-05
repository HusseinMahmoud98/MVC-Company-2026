using BusinessLogic.Dtos.DepartmentDtos;
using DataAccess.Models.DepartmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Factories
{
    public static class DepartmentFactory
    {
        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            return new DepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default
            };
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department department)
        {
            return new DepartmentDetailsDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default,
                CreatedBy = department.CreatedBy,
                LastModifiedOn = department.LastModifiedOn.HasValue ? DateOnly.FromDateTime(department.LastModifiedOn.Value) : default,
                LastModifiedBy = department.LastModifiedBy,
                IsDeleted = department.IsDeleted
            };
        }

        public static Department ToEntity(this CreateDepartmentDto createDepartmentDto)
        {
            return new Department()
            {
                Code = createDepartmentDto.Code,
                Name = createDepartmentDto.Name,
                Description = createDepartmentDto.Description,
                CreatedOn = createDepartmentDto.CreatedOn.ToDateTime(new TimeOnly())
            };
        }

        public static Department ToEntity(this UpdateDepartmentDto updateDepartmentDto)
        {
            return new Department()
            {
                Id = updateDepartmentDto.Id,
                Code = updateDepartmentDto.Code,
                Name = updateDepartmentDto.Name,
                Description = updateDepartmentDto.Description,
                CreatedOn = updateDepartmentDto.CreatedOn.ToDateTime(new TimeOnly())
            };
        }


    }
}
