using Application.Interfaces;
using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Application.Interfaces;
using IGGWebAPI.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IGGWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICreateWithUserAsync _service;


        public CustomersController(ICreateWithUserAsync cUstomer)
        {
            _service = cUstomer;
        }


        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCustomerRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.UserEmail) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.MobileNumber))
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    success = false,
                    message = "Customer name, username, email, mobile number and password are required.",
                    data = (object?)null
                });
            }

            if (request.Password.Length < 8)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    success = false,
                    message = "Password must be at least 8 characters long.",
                    data = (object?)null
                });
            }

            var allowedTypes = new[] { "Dealer", "Individual", "Customer" };

            var customerType = allowedTypes.FirstOrDefault(
                x => x.Equals(
                    request.CustomerType,
                    StringComparison.OrdinalIgnoreCase));

            if (customerType is null)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    success = false,
                    message = "Customer type must be Dealer, Individual or Customer.",
                    data = (object?)null
                });
            }

            request.CustomerType = customerType;

            try
            {
                var customerId = await _service.CreateWithUserAsync(request, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    statusCode = StatusCodes.Status201Created,
                    success = true,
                    message = "Customer and user created successfully.",
                    data = new
                    {
                        customerId,
                        customerName = request.Name,
                        customerType = request.CustomerType,
                        mobileNumber = request.MobileNumber,
                        username = request.UserName,
                        groupid = request.GroupID,
                        email = request.UserEmail,
                        UserTypeID = request.UserTypeID
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    statusCode = 409,
                    success = false,
                    message = ex.Message,
                    data = (object?)null
                });
            }
        }


        [HttpGet("{customerId:int}")]
        public async Task<IActionResult> GetByCustomerId(
           int customerId,
           CancellationToken cancellationToken)
        {
            if (customerId <= 0)
            {
                return BadRequest(new
                {
                    message = "CustomerID must be greater than zero."
                });
            }

            var customer = await _service.GetByCustomerIdAsync(
                customerId,
                cancellationToken);

            if (customer is null)
            {
                return NotFound(new
                {
                    message = $"Customer with ID {customerId} was not found."
                });
            }

            return Ok(customer);
        }
    }
}
