using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using IGGWebAPI.Application.DTOs;
using ModelContextProtocol.Protocol;

namespace IGGWebAPI.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection is not configured.");
    }


    public async Task<IEnumerable<AppUser>> GetByLoginIdentifierAsync(
        string identifier,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
            u.Id,
            u.Name,
            u.Username,
            u.Email,
            u.PasswordHash,
            u.Role,
            u.IsActive,
            u.CustomerId
        FROM dbo.Users u
        LEFT JOIN dbo.Customers c
            ON c.CustomerId = u.CustomerId
        WHERE
            u.Username = @Identifier
            OR u.Email = @Identifier
            OR c.MobileNumber = @Identifier;
        """;

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            sql,
            new { Identifier = identifier.Trim() },
            cancellationToken: cancellationToken);

        return await connection.QueryAsync<AppUser>(command);
    }

    public async Task<int> CreateAsync(
       RegisterUser user,
       CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.Users
                (Name, Email, PasswordHash, Role, GroupID,UserTypeID)
            VALUES
                (@Name, @Email, @Password, @Role,@GroupID,@UserTypeID);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            sql,
            new
            {
                user.Name,
                user.Email,
                user.Password,
                user.Role,
                user.GroupID,
                user.UserTypeID
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }
    public async Task<AppUser?> GetByUsernameOrEmailAsync(
    string username,
    string email,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT TOP (1)
            Id,
            Name,
            Username,
            Email,
            PasswordHash,
            Role,
            IsActive,
            CustomerId
        FROM dbo.Users
        WHERE Username = @Username
           OR Email = @Email;
        """;

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            sql,
            new
            {
                Username = username.Trim(),
                Email = email.Trim()
            },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<AppUser>(command);
    }
}