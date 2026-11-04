using IGGWebAPI.Application.DTOs;
using IGGWebAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ICreateWithUserAsync
    {
        Task<int> CreateWithUserAsync(
     CreateCustomerRequest customer,
     
     CancellationToken cancellationToken = default);


        Task<CustomerDetailsResponse?> GetByCustomerIdAsync(
            int customerId,
            CancellationToken cancellationToken = default);

       
        //Task<bool> CustomerOwnsVehicleAsync(
        //        int customerId,
        //        string vehicleId,
        //        CancellationToken cancellationToken);
        
    }
}
