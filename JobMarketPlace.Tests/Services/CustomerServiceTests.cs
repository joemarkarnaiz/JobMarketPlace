using FluentAssertions;
using JobMarketPlace.API.Mapping;
using JobMarketPlace.API.Services;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace JobMarketPlace.Tests.Services
{
    public class CustomerServiceTests
    {
        [Fact]
        public async Task GetAsync_ShouldReturnCustomer_WhenCustomerExists()
        {
            // Arrange
            var customerId = Guid.NewGuid();

            var repository = new Mock<ICustomerRepository>();

            repository.Setup(r => r.GetByIdAsync(customerId))
                .ReturnsAsync(new Customer
                {
                    Id = customerId,
                    FirstName = "John",
                    LastName = "Smith"
                });

            var mapper = TestMapper.Create();
            var cache = new MemoryCache(new MemoryCacheOptions());

            var service = new CustomerService(repository.Object, mapper, cache);

            // Act
            var result = await service.GetAsync(customerId);

            // Assert
            result.Should().NotBeNull();
            result!.FirstName.Should().Be("John");
            result.LastName.Should().Be("Smith");
        }
    }
}
