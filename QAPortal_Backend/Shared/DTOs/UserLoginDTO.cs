using System.ComponentModel.DataAnnotations;
namespace QAPortal_Backend.Shared.DTOs;

public class UserLoginDTO
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
