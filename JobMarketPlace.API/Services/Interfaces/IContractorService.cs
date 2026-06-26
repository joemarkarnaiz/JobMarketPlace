using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Services.Interfaces
{
    public interface IContractorService
    {
        Task<IEnumerable<ContractorDto>> SearchAsync(string search);

        Task<ContractorDto?> GetAsync(Guid id);
    }
}
