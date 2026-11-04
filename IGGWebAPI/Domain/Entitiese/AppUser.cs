namespace IGGWebAPI.Domain.Entities;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string Role { get; set; } = "User";
   public bool IsActive { get; set; }
}