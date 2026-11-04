using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Domain.Entities;

namespace IGGWebAPI.Application.Interfaces;

public interface IUserRepository
{

    Task<int> CreateAsync(RegisterUser user,CancellationToken cancellationToken = default);
    Task<IEnumerable<AppUser>> GetByLoginIdentifierAsync(
        string identifier,
        CancellationToken cancellationToken = default);
    Task<AppUser?> GetByUsernameOrEmailAsync(
    string username,
    string email,
    CancellationToken cancellationToken = default);
}