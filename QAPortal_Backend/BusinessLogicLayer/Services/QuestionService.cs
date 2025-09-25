using AutoMapper;
using Microsoft.EntityFrameworkCore;  // For AnyAsync, ToListAsync, FirstOrDefaultAsync, OrderByDescending on IQueryable
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class QuestionService(IQuestionRepository _questionRepository,IAnswerRepository _answerRepository,IMapper _mapper) : IQuestionService
    {
        public async Task<List<QuestionDTO>> GetOnlyAllQuestions()
        {
            // Business rule: Get all questions with user (no answers), ordered by CreatedAt descending
            var questions = await _questionRepository
                .GetQueryableWithUser()  // Specific IQueryable with Include(User)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<QuestionDTO>> GetAllQuestions()
        {
            // Business rule: Get all questions with user + answers, ordered by CreatedAt descending
            var questions = await _questionRepository
                .GetQueryableWithAnswers()  // Specific IQueryable with Include(User + Answers)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<QuestionDTO> GetQuestion(int id)
        {
            // Business validation: Question exists (inherited GetByIdAsync with includes via specific)
            var question = await _questionRepository
                .GetQueryableWithAnswers()  // Specific for includes
                .FirstOrDefaultAsync(q => q.Id == id);  // Compose on IQueryable for efficiency

            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {id} not found.");
            }

            return _mapper.Map<QuestionDTO>(question);
        }

        public async Task<QuestionDTO> CreateQuestion(QuestionCreateDTO questionCreateDTO, int userId)
        {
            // Business validations: Required fields
            if (string.IsNullOrEmpty(questionCreateDTO.Title) || string.IsNullOrEmpty(questionCreateDTO.Content))
            {
                throw new ArgumentException("Title and Content are required.");
            }

            // Business rule: Optional - Check if user exists (compose using User repo if injected; here, assume valid userId)

            // Map and apply business defaults
            var question = _mapper.Map<Question>(questionCreateDTO);
            question.UserId = userId;
            question.CreatedAt = DateTime.UtcNow;
            question.IsEnded = false;  // Default for new questions

            // Add (saves internally via inherited AddAsync)
            await _questionRepository.AddAsync(question);

            return _mapper.Map<QuestionDTO>(question);
        }

        public async Task<QuestionDTO> UpdateQuestion(int id, QuestionCreateDTO questionCreateDTO, int userId, string userRole)
        {
            // Business validation: Question exists (inherited GetByIdAsync)
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            // Business authorization: Admin or owner
            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or the question owner can update questions.");
            }

            // Business rules: Update only provided fields (Title/Content; assume no other changes)
            if (!string.IsNullOrEmpty(questionCreateDTO.Title))
            {
                question.Title = questionCreateDTO.Title;
            }
            if (!string.IsNullOrEmpty(questionCreateDTO.Content))
            {
                question.Content = questionCreateDTO.Content;
            }

            // Update (saves internally via inherited UpdateAsync)
            await _questionRepository.UpdateAsync(question);  // async void - fire-and-forget

            return _mapper.Map<QuestionDTO>(question);
        }

        public async Task DeleteQuestion(int id, int userId, string userRole)
        {
            // Business validation: Question exists (inherited GetByIdAsync)
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            // Business authorization: Admin or owner
            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or the question owner can delete questions.");
            }

            var answers = await _answerRepository.GetQueryableByQuestionId(question.Id).ToListAsync();
            foreach (var answer in answers)
            {
                await _answerRepository.DeleteAsync(answer);
            }

            // Delete (saves internally via inherited DeleteAsync)
            await _questionRepository.DeleteAsync(question);  // async void - fire-and-forget
        }

        // Additional method from your repo (business logic: auth + update IsEnded)
        public async Task<bool> EndConversationAsync(int questionId, int userId, string userRole)
        {
            // Business validation: Question exists (inherited GetByIdAsync)
            var question = await _questionRepository.GetByIdAsync(questionId);
            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {questionId} not found.");
            }

            // Business authorization: Admin or owner
            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or question owners can end conversations.");
            }

            // Business rule: Mark as ended
            question.IsEnded = true;

            // Update (saves internally via inherited UpdateAsync)
            await _questionRepository.UpdateAsync(question);  // async void - fire-and-forget

            return true;
        }

        // Additional method: Get user's questions (composed via specific IQueryable)
        public async Task<List<QuestionDTO>> GetQuestionsByUserIdAsync(int userId)
        {
            // Business rule: Get questions for specific user, ordered by CreatedAt descending
            // (Optional auth: self or admin - add if needed via injected IAuthService)
            var questions = await _questionRepository
                .GetQueryableByUserId(userId)  // Specific IQueryable
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();  // Add .Include(q => q.Answers) if needed

            return _mapper.Map<List<QuestionDTO>>(questions);
        }
    }
}
