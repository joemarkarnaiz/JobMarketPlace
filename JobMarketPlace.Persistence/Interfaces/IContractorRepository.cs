using JobMarketPlace.Persistence.Entities;

namespace JobMarketPlace.Persistence.Interfaces
{
    public interface IContractorRepository : IRepository<Contractor>
    {
        Task<IEnumerable<Contractor>> SearchAsync(string search);
    }
}
