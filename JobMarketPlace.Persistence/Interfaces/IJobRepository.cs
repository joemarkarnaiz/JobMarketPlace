using JobMarketPlace.Persistence.Entities;

namespace JobMarketPlace.Persistence.Interfaces
{
    public interface IJobRepository : IRepository<Job>
    {
        Task<IEnumerable<Job>> GetOpenJobsAsync();
    }
}
