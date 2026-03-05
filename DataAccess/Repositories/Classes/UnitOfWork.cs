using DataAccess.Data.Contexts;
using DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Lazy<IDepartmentRepository> _departmentRepository;
        private readonly Lazy<IEmployeeRepository> _employeeRepository;
        private readonly AppDbContext _appDbContext;

        public UnitOfWork(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _departmentRepository = new Lazy<IDepartmentRepository>(() => new DepartmentRepository(appDbContext));
            _employeeRepository = new Lazy<IEmployeeRepository>(() => new EmployeeRepository(appDbContext));
        }

        public IDepartmentRepository DepartmentRepository => _departmentRepository.Value;
        public IEmployeeRepository EmployeeRepository => _employeeRepository.Value;

        public int SaveChanges() => _appDbContext.SaveChanges();
        
    }
}
