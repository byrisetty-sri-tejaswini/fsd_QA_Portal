using System.ComponentModel.DataAnnotations;

namespace QAPortal_Backend.Shared.DTOs;

public class QuestionCreateDTO
{
    [Required]
    public string Title { get; set; }

    [Required]
    public string Content { get; set; }
}

