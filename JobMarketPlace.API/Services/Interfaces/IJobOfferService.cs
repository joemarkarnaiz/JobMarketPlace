using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Services.Interfaces
{
    public interface IJobOfferService
    {
        Task<Guid> CreateAsync(CreateJobOfferDto dto);

        Task<IEnumerable<JobOfferDto>> GetByJobAsync(Guid jobId);

        Task UpdateAsync(Guid id, UpdateJobOfferDto dto);

        Task DeleteAsync(Guid id);
    }
}
