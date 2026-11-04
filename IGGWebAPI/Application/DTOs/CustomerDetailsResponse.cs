
namespace IGGWebAPI.Application.DTOs;

public class CustomerDetailsResponse
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CustomerType { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string MobileNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<CustomerUserDetails> Users { get; set; } = new();
}

public class CustomerUserDetails
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int GroupID { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int UserTypeID { get; set; }
}
