using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly QAPortalDbContext _context;
        private DbSet<TEntity> _dbSet;

        public GenericRepository(QAPortalDbContext context)
        {
            this._context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public IQueryable<TEntity> GetAll()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(TEntity obj)
        {
            await _dbSet.AddAsync(obj);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity obj)
        {
            _dbSet.Attach(obj);
            _context.Entry(obj).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TEntity obj)
        {
            _dbSet.Remove(obj);
           await _context.SaveChangesAsync();

        }
        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
            
        }
    }
}