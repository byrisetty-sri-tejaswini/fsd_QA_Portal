using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IAnswerService
    {
        Task<List<AnswerDTO>> GetAnswersByQuestionIdAsync(int questionId);
        Task<AnswerDTO> GetAnswerByIdAsync(int id);
        Task<AnswerDTO> CreateAnswerAsync(AnswerCreateDTO answerCreateDTO, int userId, int questionId);
        Task<AnswerDTO> UpdateAnswerAsync(int id, AnswerCreateDTO answerCreateDTO, int userId, string userRole);
        Task DeleteAnswerAsync(int id, int userId, string userRole);
    }
}
