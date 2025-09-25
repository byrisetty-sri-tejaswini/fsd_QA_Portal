using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// All the user specific details will be there
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<UserDTO> GetUserProfileAsync(int userId);

        /// <summary>
        /// Admin adds the new user and also for user registration
        /// </summary>
        /// <param name="userCreateDto"></param>
        /// <returns></returns>
        // Task<UserDTO> CreateUserAsync(UserCreateDTO userCreateDto, bool autoApprove);
        
        /// <summary>
        /// List of all the users in the database
        /// </summary>
        /// <returns></returns>
        Task<List<UserDTO>> GetAllUsers();

        /// <summary>
        /// All the users who requested for the approval of Post permissions
        /// </summary>
        /// <returns></returns>
        Task<List<UserDTO>> GetAllUsersForApproval();

        /// <summary>
        /// Admin approving the user default user who requested for post permissions
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> ApproveUser(int userId);

        /// <summary>
        /// to get a specific user by there id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<UserDTO> GetUserById(int id);

        /// <summary>
        /// Default user sends the request to the admin for post permissions
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task SendPostRequestAsync(int userId);

        /// <summary>
        /// Admin Updates the user details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userUpdateDTO"></param>
        /// <returns></returns>
        Task<UserDTO> UpdateUser(int id, UserUpdateDTO userUpdateDTO);

        /// <summary>
        /// Admin deletes the user 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="currentUserId"></param>
        /// <param name="currentUserRole"></param>
        /// <returns></returns>
        Task DeleteUser(int id, int currentUserId, string currentUserRole);

        /// <summary>
        /// Admin Ends the Question Conversation
        /// </summary>
        /// <param name="questionId"></param>
        /// <param name="UserId"></param>
        /// <param name="userRole"></param>
        /// <returns></returns>
        Task<bool> EndConversationAsync(int questionId, int UserId, string userRole);

        /// <summary>
        /// Getting the Questions specific to a User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<List<QuestionDTO>> GetUserQuestionsAsync(int userId);

        /// <summary>
        /// Getting the answers specific to a USer
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<List<AnswerDTO>> GetUserAnswersAsync(int userId);

    }
}