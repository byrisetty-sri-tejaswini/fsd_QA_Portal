using System.ComponentModel.DataAnnotations;

namespace QAPortal_Backend.Shared.DTOs;

public class AnswerDTO
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int QuestionId { get; set; }
    public string QuestionTitle { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AnswerCreateDTO
{
    [Required]
    public string Content { get; set; }

}
