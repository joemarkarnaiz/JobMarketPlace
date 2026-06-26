using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Persistence.Repositories
{
    public class JobOfferRepository
     : Repository<JobOffer>, IJobOfferRepository
    {
        public JobOfferRepository(MarketplaceDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<JobOffer>> GetByJobAsync(Guid jobId)
        {
            return await _context.JobOffers
                .Include(o => o.Contractor)
                .Where(o => o.JobId == jobId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
