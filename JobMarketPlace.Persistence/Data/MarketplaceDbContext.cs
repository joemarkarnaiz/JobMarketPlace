using JobMarketPlace.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Persistence.Data
{
    public class MarketplaceDbContext : DbContext
    {
        public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Contractor> Contractors => Set<Contractor>();

        public DbSet<Job> Jobs => Set<Job>();

        public DbSet<JobOffer> JobOffers => Set<JobOffer>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Customer>()
                .HasIndex(x => x.LastName);

            builder.Entity<Contractor>()
                .HasIndex(x => x.Name);

            builder.Entity<Job>()
                .HasIndex(x => x.CustomerId);

            builder.Entity<JobOffer>()
                .HasIndex(x => x.JobId);

            builder.Entity<JobOffer>()
                .HasIndex(x => x.ContractorId);

            builder.Entity<Customer>()
                .HasMany(c => c.Jobs)
                .WithOne(j => j.Customer)
                .HasForeignKey(j => j.CustomerId);

            builder.Entity<Job>()
                .HasMany(j => j.JobOffers)
                .WithOne(o => o.Job)
                .HasForeignKey(o => o.JobId);

            builder.Entity<Contractor>()
                .HasMany(c => c.JobOffers)
                .WithOne(o => o.Contractor)
                .HasForeignKey(o => o.ContractorId);

            builder.Entity<Job>()
                .HasOne(j => j.AcceptedOffer)
                .WithMany()
                .HasForeignKey(j => j.AcceptedOfferId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
