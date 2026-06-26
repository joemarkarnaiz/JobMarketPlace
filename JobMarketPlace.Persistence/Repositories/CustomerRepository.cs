using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Persistence.Repositories
{
    public class CustomerRepository
     : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(MarketplaceDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Customer>> SearchAsync(string search)
        {
            return await _context.Customers
                .AsNoTracking()
                .Where(x =>
                    x.LastName.StartsWith(search) ||
                    x.Id.ToString() == search)
                .OrderBy(x => x.LastName)
                .Take(50)
                .ToListAsync();
        }
    }
}
