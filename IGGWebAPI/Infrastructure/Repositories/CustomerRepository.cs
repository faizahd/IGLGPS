
using Application.Interfaces;
using Dapper;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Infrastructure.Data;

namespace IGGWebAPI.Infrastructure.Repositories;

public sealed class CustomerRepository : ICreateWithUserAsync
{
    private readonly DapperContext _context;

    public CustomerRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<int> CreateWithUserAsync(
        CreateCustomerRequest customer,
        CancellationToken cancellationToken = default)
    {
        const string insertCustomerSql = """
            INSERT INTO dbo.Customers
                (Name, CustomerType, Email, MobileNumber, Address, IsActive)
            VALUES
                (@Name, @CustomerType, @Email, @MobileNumber, @Address, @IsActive);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        const string updateCustomerSql = """
            UPDATE dbo.Customers
            SET Name = @Name,
                CustomerType = @CustomerType,
                Email = @Email,
                MobileNumber = @MobileNumber,
                Address = @Address
            WHERE CustomerId = @CustomerId;
            """;

        const string insertUserSql = """
            INSERT INTO dbo.Users
                (Name, Username, Email, PasswordHash, GroupID,
                 Role, IsActive, CustomerId, UserTypeID)
            VALUES
                (@Name, @Username, @Email, @PasswordHash, @GroupID,
                 @Role, @IsActive, @CustomerId, @UserTypeID);
            """;

        const string updateUserSql = """
            UPDATE dbo.Users
            SET Name = @Name,
                Username = @Username,
                Email = @Email,
                GroupID = @GroupID,
                UserTypeID = @UserTypeID
            WHERE Id = @UserId
              AND CustomerId = @CustomerId;
            """;

        using var connection = _context.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            int customerId;

            if (customer.CustomerId <= 0)
            {
                // CREATE CUSTOMER
                customerId = await connection.ExecuteScalarAsync<int>(
                    new CommandDefinition(
                        insertCustomerSql,
                        new
                        {
                            customer.Name,
                            customer.CustomerType,
                            customer.Email,
                            customer.MobileNumber,
                            customer.Address,
                            IsActive = true
                        },
                        transaction,
                        cancellationToken: cancellationToken));

                // CREATE LINKED USER
                if (string.IsNullOrWhiteSpace(customer.Password))
                {
                    throw new ArgumentException(
                        "Password is required when creating a user.");
                }

                await connection.ExecuteAsync(
                    new CommandDefinition(
                        insertUserSql,
                        new
                        {
                            Name = customer.UserName,
                            Username = customer.UserName,
                            Email = customer.UserEmail,

                            // Must already be a password hash.
                            PasswordHash = customer.Password,

                            GroupID = customer.GroupID,
                            Role = "User",
                            IsActive = true,
                            CustomerId = customerId,
                            UserTypeID = customer.UserTypeID
                        },
                        transaction,
                        cancellationToken: cancellationToken));
            }
            else
            {
                // UPDATE EXISTING CUSTOMER
                customerId = customer.CustomerId;

                var customerRows = await connection.ExecuteAsync(
                    new CommandDefinition(
                        updateCustomerSql,
                        customer,
                        transaction,
                        cancellationToken: cancellationToken));

                if (customerRows == 0)
                {
                    throw new KeyNotFoundException(
                        "Customer not found.");
                }

                // UPDATE THE SPECIFIC USER LINKED TO THIS CUSTOMER.
                var userRows = await connection.ExecuteAsync(
                    new CommandDefinition(
                        updateUserSql,
                        new
                        {
                            Name = customer.UserName,
                            Username = customer.UserName,
                            Email = customer.UserEmail,
                            GroupID = customer.GroupID,
                            UserTypeID = customer.UserTypeID,
                            customer.UserId,
                            customer.CustomerId
                        },
                        transaction,
                        cancellationToken: cancellationToken));

                if (userRows == 0)
                {
                    throw new KeyNotFoundException(
                        "User not found for this customer.");
                }
            }

            await transaction.CommitAsync(cancellationToken);

            return customerId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<CustomerDetailsResponse?> GetByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
            CustomerId,
            Name,
            CustomerType,
            Email,
            MobileNumber,
            Address,
            IsActive,
            CreatedAt
        FROM dbo.Customers
        WHERE CustomerId = @CustomerId;

        SELECT
            Id,
            Name,
            Username,
            Email,
            GroupID,
            Role,
            IsActive,
            UserTypeID
        FROM dbo.Users
        WHERE CustomerId = @CustomerId
        ORDER BY Id;
        """;

        using var connection = _context.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        using var results = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new { CustomerId = customerId },
                cancellationToken: cancellationToken));

        var customer = await results.ReadSingleOrDefaultAsync<CustomerDetailsResponse>();

        if (customer is null)
        {
            return null;
        }

        customer.Users = (await results.ReadAsync<CustomerUserDetails>()).ToList();

        return customer;
    }

}
