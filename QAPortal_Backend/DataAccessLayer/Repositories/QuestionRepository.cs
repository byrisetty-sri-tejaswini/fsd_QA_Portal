using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(QAPortalDbContext context) : base(context)
        {
        }

        public IQueryable<Question> GetQueryableByUserId(int userId)
        {
            return GetAll().Where(q => q.UserId == userId);
        }

        public IQueryable<Question> GetQueryableWithUser ()
        {
            return GetAll().Include(q => q.User);
        }

        public IQueryable<Question> GetQueryableWithAnswers()
        {
            return GetAll().Include(q => q.User).Include(q => q.Answers).ThenInclude(a => a.User);
        }
    }
}
