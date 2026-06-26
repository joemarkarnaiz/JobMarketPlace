using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Mapping;
using JobMarketPlace.API.Services;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace JobMarketPlace.Tests.Services
{
    public class JobServiceTests
    {
        [Fact]
        public async Task CreateAsync_ShouldCreateJob()
        {
            var customerId = Guid.NewGuid();

            var customerRepo = new Mock<ICustomerRepository>();

            customerRepo.Setup(x => x.GetByIdAsync(customerId))
                .ReturnsAsync(new Customer
                {
                    Id = customerId
                });

            var jobRepo = new Mock<IJobRepository>();

            var mapper = TestMapper.Create();
            var cache = new MemoryCache(new MemoryCacheOptions());

            var service = new JobService(
                jobRepo.Object,
                customerRepo.Object,
                Mock.Of<IJobOfferRepository>(),
                mapper,
                cache);

            var dto = new CreateJobDto
            {
                CustomerId = customerId,
                Budget = 1000,
                Description = "Paint my house",
                StartDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(5)
            };

            var id = await service.CreateAsync(dto);

            jobRepo.Verify(r => r.AddAsync(It.IsAny<Job>()), Times.Once);

            jobRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
