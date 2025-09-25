using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Interfaces;

public interface IAnswerRepository:IGenericRepository<Answer>
{
    IQueryable<Answer> GetQueryableByQuestionId(int questionId);
        IQueryable<Answer> GetQueryableByUserId(int userId);
        IQueryable<Answer> GetQueryableWithUserAndQuestion();
}