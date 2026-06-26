using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Services.Interfaces
{
    public interface IJobService
    {
        Task<IEnumerable<JobDto>> GetOpenJobs();
        Task<JobDto?> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, UpdateJobDto dto);
        Task DeleteAsync(Guid id);
        Task AcceptOffer(Guid jobId, Guid offerId);
        Task<Guid> CreateAsync(CreateJobDto dto);

    }
}
