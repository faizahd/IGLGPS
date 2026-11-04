namespace IGGWebAPI.Application.DTOs;

public class RegisterRequest
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
public class RegisterUser
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
    public string Role { get; set; }
    public int GroupID { get; set;  }
    public int UserTypeID { get; set; }
}