using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Persistence.Repositories
{
    public class JobRepository
      : Repository<Job>, IJobRepository
    {
        public JobRepository(MarketplaceDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Job>> GetOpenJobsAsync()
        {
            return await _context.Jobs
                .Include(j => j.Customer)
                .Include(j => j.JobOffers)
                .Where(j => j.AcceptedOfferId == null)
                .AsNoTracking()
                .ToListAsync();
        }

        public override async Task<Job?> GetByIdAsync(Guid id)
        {
            return await _context.Jobs
                .Include(j => j.Customer)
                .Include(j => j.JobOffers)
                .FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
