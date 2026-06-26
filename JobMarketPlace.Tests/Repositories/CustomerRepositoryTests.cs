using FluentAssertions;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Exceptions;
using JobMarketPlace.API.Mapping;
using JobMarketPlace.API.Services;
using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using JobMarketPlace.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace JobMarketPlace.Tests.Repositories
{
    public class CustomerRepositoryTests
    {
        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenCustomerDoesNotExist()
        {
            var customerRepo = new Mock<ICustomerRepository>();

            customerRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Customer?)null);

            var mapper = TestMapper.Create();
            var cache = new MemoryCache(new MemoryCacheOptions());

            var service = new JobService(
                Mock.Of<IJobRepository>(),
                customerRepo.Object,
                Mock.Of<IJobOfferRepository>(),
                mapper,
                cache);

            Func<Task> action = () => service.CreateAsync(new CreateJobDto());

            await action.Should()
                .ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task Search_ShouldFindSmith()
        {
            var options =
                new DbContextOptionsBuilder<MarketplaceDbContext>()
                    .UseInMemoryDatabase("Customers")
                    .Options;

            using var context = new MarketplaceDbContext(options);

            context.Customers.Add(new Customer
            {
                FirstName = "John",
                LastName = "Smith"
            });

            context.SaveChanges();

            var repo = new CustomerRepository(context);

            var result = await repo.SearchAsync("Smi");

            result.Should().HaveCount(1);
        }
    }
}
