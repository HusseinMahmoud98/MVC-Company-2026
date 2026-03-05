using BusinessLogic.Dtos.DepartmentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.Interfaces
{
    public interface IDepartmentService
    {
        public Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync();
        public Task<DepartmentDetailsDto?> GetDepartmentById(int id);
        public int CreateDepartment(CreateDepartmentDto createDepartmentDto);
        public int UpdateDepartment(UpdateDepartmentDto updateDepartmentDto);
        public Task<bool> DeleteDepartmentAsync(int id);
    }
}
