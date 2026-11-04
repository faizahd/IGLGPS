using Application.DTOs;
using IGGWebAPI.Application.DTOs;

namespace IGGWebAPI.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
    Task<bool> RegisterAsync(
        RegisterUser request,
        CancellationToken cancellationToken = default);
    
   
}