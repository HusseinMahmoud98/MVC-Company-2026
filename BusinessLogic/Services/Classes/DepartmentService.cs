using BusinessLogic.Dtos.DepartmentDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.Interfaces;
using DataAccess.Models;
using DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.Classes
{
    public class DepartmentService(IUnitOfWork _unitOfWork) : IDepartmentService
    {
        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments =  await _unitOfWork.DepartmentRepository.GetAllAsync();

            //return departments.Select(D => new DepartmentDto
            //{ 
            //    Id = D.Id,
            //    Name = D.Name,
            //    Code = D.Code,
            //    Description = D.Description,
            //    DateOfCreation = D.CreatedOn.HasValue ? DateOnly.FromDateTime(D.CreatedOn.Value) : default
            //    //default value 01/01/0001
            //});

            return departments.Select(D => D.ToDepartmentDto());
        }
        public async Task<DepartmentDetailsDto?> GetDepartmentById(int id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            return department is null ? null : department.ToDepartmentDetailsDto();
        }
        public int CreateDepartment(CreateDepartmentDto createDepartmentDto)
        {
            _unitOfWork.DepartmentRepository.Add(createDepartmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        public int UpdateDepartment(UpdateDepartmentDto updateDepartmentDto)
        {
            _unitOfWork.DepartmentRepository.Update(updateDepartmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);

            if (department is null)
                return false;

           _unitOfWork.DepartmentRepository.Remove(department);
            return _unitOfWork.SaveChanges() > 0;
        }

       

       
    }
}
