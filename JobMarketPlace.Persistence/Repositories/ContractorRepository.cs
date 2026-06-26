using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Persistence.Repositories
{
    public class ContractorRepository
      : Repository<Contractor>, IContractorRepository
    {
        public ContractorRepository(MarketplaceDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Contractor>> SearchAsync(string search)
        {
            return await _context.Contractors
                .AsNoTracking()
                .Where(x =>
                    x.Name.StartsWith(search) ||
                    x.Id.ToString() == search)
                .OrderBy(x => x.Name)
                .Take(50)
                .ToListAsync();
        }
    }
}
