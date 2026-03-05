using DataAccess.Models.Shared.Classes;
using System.Linq.Expressions;

namespace DataAccess.Repositories.Interfaces
{
    public interface IGenericRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
    {
        void Add(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync(bool WithTracking = false);
        Task<IEnumerable<TResult>> GetAllAsync<TResult>(Expression<Func<TEntity, TResult>> Selector);
        Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity?> GetByIdAsync(TKey id);
        void Remove(TEntity entity);
        void Update(TEntity entity);
    }
}