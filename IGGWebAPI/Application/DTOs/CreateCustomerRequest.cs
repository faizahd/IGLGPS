namespace IGGWebAPI.Application.DTOs;

public class CreateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string CustomerType { get; set; } = "Customer";
    public string? Email { get; set; }
    public string MobileNumber { get; set; } = string.Empty;
    public string? Address { get; set; }

    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    
    public string Role { get; set; }
    public int GroupID { get; set; }
    public int UserTypeID { get; set; }
    public int CustomerId { get; set;  }    
    public int UserId { get; set; }
}