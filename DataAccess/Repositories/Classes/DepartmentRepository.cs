using DataAccess.Data.Contexts;
using DataAccess.Models.DepartmentModel;
using DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories.Classes
{
    public class DepartmentRepository(AppDbContext _appDbContext) 
        : GenericRepository<int,  Department>(_appDbContext), IDepartmentRepository
    {
        //#region CRUD Operations
        ////CRUD Operations
        ////Get All
        ////Get By Id
        ////Update
        ////Delete
        ////Insert

        //#region Get All
        //public async Task<IEnumerable<Department>> GetAllAsync(bool WithTracking = false)
        //    => await (WithTracking ? _appDbContext.Departments.ToListAsync() : _appDbContext.Departments.AsNoTracking().ToListAsync());
        //#endregion

        //#region Get By Id
        //public async Task<Department?> GetByIdAsync(int id)
        //   => await _appDbContext.Departments.FindAsync(id);
        //#endregion

        //#region Update
        //public int Update(Department department)
        //{
        //    _appDbContext.Departments.Update(department);
        //    return _appDbContext.SaveChanges();
        //}
        //#endregion

        //#region Delete
        //public int Remove(Department department)
        //{
        //    _appDbContext.Departments.Remove(department);
        //    return _appDbContext.SaveChanges();
        //}
        //#endregion

        //#region Insert
        //public int Add(Department department)
        //{
        //    _appDbContext.Departments.Add(department);
        //    return _appDbContext.SaveChanges();
        //}
        //#endregion

        //#endregion
    }
}
