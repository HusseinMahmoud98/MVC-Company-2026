using AutoMapper;
using BusinessLogic.Dtos.EmployeeDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.AttachmentService;
using BusinessLogic.Services.Interfaces;
using DataAccess.Models.EmployeeModel;
using DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.Classes
{
    public class EmployeeService(IUnitOfWork _unitOfWork, IMapper _mapper, IAttachmentService _attachmentService)
        : IEmployeeService
    {
        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync(string? EmployeeSearchName)
        {
            IEnumerable<Employee> employees;

            if (string.IsNullOrWhiteSpace(EmployeeSearchName))
                employees = await _unitOfWork.EmployeeRepository.GetAllAsync();

            else
                employees = await _unitOfWork.EmployeeRepository.GetAllAsync(E => E.Name.ToLower().Contains(EmployeeSearchName.ToLower()));

            //Src = IEnumerable<EmployeeDto>
            //Destination = Employee
            return _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDetailsDto?> GetEmployeeById(int id)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(id);
            return employee is null ? null : _mapper.Map<Employee,EmployeeDetailsDto>(employee);
        }
        public int CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            var employee = _mapper.Map<CreateEmployeeDto, Employee>(createEmployeeDto);

            if (createEmployeeDto.Image is not null)
            {
                employee.ImageName = _attachmentService.Upload(createEmployeeDto.Image,"Images");
            }

            _unitOfWork.EmployeeRepository.Add(employee); 
            return _unitOfWork.SaveChanges();
        }

        public int UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = _mapper.Map<UpdateEmployeeDto,Employee>(updateEmployeeDto);
            _unitOfWork.EmployeeRepository.Update(employee);

            if (updateEmployeeDto.Image is not null)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(updateEmployeeDto.ImageName))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Images", updateEmployeeDto.ImageName);
                    _attachmentService.Delete(oldFilePath);
                }

                // Upload new image
                var newFileName = _attachmentService.Upload(updateEmployeeDto.Image, "Images");
                employee.ImageName = newFileName;
            }
            else
            {
                // No new image → keep old one
                employee.ImageName = updateEmployeeDto.ImageName;
            }


            return _unitOfWork.SaveChanges();
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(id);

            if (employee is null) return false;

            employee.IsDeleted = true;

            _unitOfWork.EmployeeRepository.Update(employee);

            return _unitOfWork.SaveChanges() > 0;
        }
    }
}
