using IGGWebAPI.Domain.Entities;

namespace IGGWebAPI.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(AppUser user);
}