using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> SearchAsync(string search);

        Task<CustomerDto?> GetAsync(Guid id);
    }
}
