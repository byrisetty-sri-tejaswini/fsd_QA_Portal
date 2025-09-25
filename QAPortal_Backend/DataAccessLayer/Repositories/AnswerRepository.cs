using Microsoft.EntityFrameworkCore;  // For Include, Where, OrderByDescending on IQueryable
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class AnswerRepository : GenericRepository<Answer>, IAnswerRepository
    {
        public AnswerRepository(QAPortalDbContext context) : base(context)
        {
        }

        public IQueryable<Answer> GetQueryableByQuestionId(int questionId)
        {
            return GetAll().Where(a => a.QuestionId == questionId);
        }

        public IQueryable<Answer> GetQueryableByUserId(int userId)
        {
            return GetAll().Where(a => a.UserId == userId);
        }

        public IQueryable<Answer> GetQueryableWithUserAndQuestion()
        {
            return GetAll().Include(a => a.User).Include(a => a.Question);
        }

    
    }
}
