using Application.DTOs;
using Application.Interfaces;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace IGGWebAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    public AuthService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService, IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher<AppUser> passwordHasher, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _refreshTokenRepository = refreshTokenRepository;
        _configuration = configuration;
    }

    
    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var identifier = request.Identifier.Trim();

        // Find users by username, email, or linked customer's mobile number.
        var users = await _userRepository.GetByLoginIdentifierAsync(
            identifier.Trim(),
            cancellationToken);

        foreach (var user in users)
        {
            if (!user.IsActive)
                continue;

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
                continue;

            var (token, expiresAt) =
                _jwtTokenService.GenerateToken(user);

            return new LoginResponse
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresAtUtc = expiresAt,
                UserId = user.Id,
                customerId = user.CustomerId,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

        return null;
    }

    public async Task<bool> RegisterAsync(
    RegisterUser request,
    CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();

        var existingUser = await _userRepository.GetByLoginIdentifierAsync(
            email, cancellationToken);

        if (existingUser is not null)
            return false;

        var user = new AppUser
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = "User",
            IsActive = true


        };

        request.Password = _passwordHasher.HashPassword(
            user,
            request.Password);

        await _userRepository.CreateAsync(request, cancellationToken);

        return true;
    }
   
}