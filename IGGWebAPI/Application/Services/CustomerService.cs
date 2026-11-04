using Application.Interfaces;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services
{
    public class CustomerService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICreateWithUserAsync _createCustomer;
        private readonly IPasswordHasher<AppUser> _passwordHasher;
        public CustomerService(IUserRepository repository, ICreateWithUserAsync createCustomer, IPasswordHasher<AppUser> passwordHasher)
        {
            _userRepository = repository;
            _createCustomer = createCustomer; 
            _passwordHasher = passwordHasher;
        }

        public async Task<int> CreateWithUserAsync(
            CreateCustomerRequest request,
            CancellationToken cancellationToken = default)
        {
            var username = request.UserName.Trim();
            var email = request.UserEmail.Trim();
            var mobileNumber = request.MobileNumber.Trim();

            // Check uniqueness before inserting.
            var existingUser = await _userRepository.GetByUsernameOrEmailAsync(
                username, email, cancellationToken);

            if (existingUser is not null)
                throw new InvalidOperationException(
                    "Username or email already exists.");

            var customer = new Customer
            {
                Name = request.Name.Trim(),
                CustomerType = request.CustomerType,
                Email = request.Email?.Trim(),
                MobileNumber = mobileNumber,
                Address = request.Address?.Trim(),
                IsActive = true
            };

            var user = new AppUser
            {
                Name = username,
                Username = username,
                Email = email,
                Role = "User",
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user, request.Password);

            return await _createCustomer.CreateWithUserAsync(request,cancellationToken);
        }

    }
}
