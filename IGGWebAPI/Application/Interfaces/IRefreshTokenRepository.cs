using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<bool> SaveAsync(
            int userId,
            string tokenHash,
            DateTime expiresAtUtc);

       

    }
}
