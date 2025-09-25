using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IQuestionRepository: IGenericRepository<Question>
    {
        IQueryable<Question> GetQueryableByUserId(int userId);
        IQueryable<Question> GetQueryableWithUser (); 
        IQueryable<Question> GetQueryableWithAnswers();
    }
}