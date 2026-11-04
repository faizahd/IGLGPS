using Application.DTOs;
using Application.Interfaces;
using IGGWebAPI.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using System.Transactions;
namespace Infrastructure.Repositories
{
    public sealed class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly DapperContext _context;

        public RefreshTokenRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveAsync(
            int userId,
            string tokenHash,
            DateTime expiresAtUtc)
        {
            using var connection = _context.CreateConnection();

            const string sql = @"
            INSERT INTO dbo.RefreshTokens
                (UserId, TokenHash, ExpiresAtUtc)
            VALUES
                (@UserId, @TokenHash, @ExpiresAtUtc);";

            var rows = await connection.ExecuteAsync(sql, new
            {
                UserId = userId,
                TokenHash = tokenHash,
                ExpiresAtUtc = expiresAtUtc
            });

            return rows > 0;
        }

       
    }
}
