using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{

    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly QAPortalDbContext _context;

        public UserRepository(QAPortalDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<User> GetQueryableByRole(UserRole userRole)
        {
            return GetAll().Where(u => u.Role == userRole);
        }
        

        public IQueryable<User> GetQueryableByUsername(string username)
        {
            return GetAll().Where(u => u.Username == username);
        }
        
        public IQueryable<User> GetQueryableByEmail(string email)
        {
            return GetAll().Where(u => u.Email == email);
        }

        
    }
}