using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        Task<TEntity> GetByIdAsync(int id);
        Task AddAsync(TEntity obj);
        Task UpdateAsync(TEntity obj);
        Task DeleteAsync(TEntity obj);
        Task SaveAsync();

    }
}