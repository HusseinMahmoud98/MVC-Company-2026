using DataAccess.Data.Contexts;
using DataAccess.Models.Shared.Classes;
using DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories.Classes
{
    public class GenericRepository<TKey, TEntity>(AppDbContext _appDbContext) : IGenericRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
    {
        #region CRUD Operations
        //CRUD Operations
        //Get All
        //Get By Id
        //Update
        //Delete
        //Insert

        #region Get All
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool WithTracking = false)
            => await (WithTracking ? _appDbContext.Set<TEntity>().Where(E => E.IsDeleted == false).ToListAsync() : 
            _appDbContext.Set<TEntity>().Where(E => E.IsDeleted == false).AsNoTracking().ToListAsync());

        public async Task<IEnumerable<TResult>> GetAllAsync<TResult>(Expression<Func<TEntity, TResult>> Selector)
        {
            return await _appDbContext.Set<TEntity>()
                .Where(E => E.IsDeleted != true)
                .Select(Selector)
                .ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _appDbContext.Set<TEntity>().Where(predicate).ToListAsync();
        }
        #endregion

        #region Get By Id
        public async Task<TEntity?> GetByIdAsync(TKey id)
           => await _appDbContext.Set<TEntity>().FindAsync(id);
        #endregion

        #region Update
        public void Update(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Update(entity);
            //return _appDbContext.SaveChanges();
        }
        #endregion

        #region Delete
        public void Remove(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Remove(entity);
            //return _appDbContext.SaveChanges();
        }
        #endregion

        #region Insert
        public void Add(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Add(entity);
            //return _appDbContext.SaveChanges();
        }
        #endregion

        #endregion
    }
}
