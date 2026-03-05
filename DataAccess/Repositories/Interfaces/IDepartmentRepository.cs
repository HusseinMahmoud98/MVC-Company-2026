using DataAccess.Models.DepartmentModel;

namespace DataAccess.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        void Add(Department department);
        Task<IEnumerable<Department>> GetAllAsync(bool WithTracking = false);
        Task<Department?> GetByIdAsync(int id);
        void Remove(Department department);
        void Update(Department department);
    }
}