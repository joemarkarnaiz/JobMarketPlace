using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;

namespace JobMarketPlace.Persistence.Seed
{
    public static class SeedData
    {
        public static void Initialize(MarketplaceDbContext context)
        {
            if (context.Customers.Any())
                return;

            var customers = new List<Customer>
        {
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Smith"
            },
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "Mary",
                LastName = "Johnson"
            },
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "Peter",
                LastName = "Williams"
            }
        };

            var contractors = new List<Contractor>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "ABC Builders",
                Rating = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Fast Electric",
                Rating = 4
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Elite Plumbing",
                Rating = 5
            }
        };

            context.Customers.AddRange(customers);
            context.Contractors.AddRange(contractors);

            context.SaveChanges();
        }
    }
}
