using QAPortal_Backend.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IQuestionService
    {
        Task<List<QuestionDTO>> GetOnlyAllQuestions();
        Task<List<QuestionDTO>> GetAllQuestions();
        Task<QuestionDTO> GetQuestion(int id);
        Task<QuestionDTO> CreateQuestion(QuestionCreateDTO questionCreateDTO, int userId);
        Task<QuestionDTO> UpdateQuestion(int id, QuestionCreateDTO questionCreateDTO, int userId, string userRole);
        Task DeleteQuestion(int id, int userId, string userRole);
        Task<bool> EndConversationAsync(int questionId, int userId, string userRole);
        Task<List<QuestionDTO>> GetQuestionsByUserIdAsync(int userId);
    }
}
