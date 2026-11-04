using System.ComponentModel.DataAnnotations;

namespace IGGWebAPI.Application.DTOs;

public class LoginRequest
{
    [Required]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}