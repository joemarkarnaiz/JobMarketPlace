using AutoMapper;
using JobMarketPlace.API.Services;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using FluentAssertions;
using JobMarketPlace.API.Mapping;

namespace JobMarketPlace.Tests.Services
{
    public class ContractorServiceTests
    {
        private readonly Mock<IContractorRepository> _repository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ContractorService _service;

        public ContractorServiceTests()
        {
            _repository = new Mock<IContractorRepository>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            _mapper = config.CreateMapper();

            _cache = new MemoryCache(new MemoryCacheOptions());

            _service = new ContractorService(
                _repository.Object,
                _mapper,
                _cache);
        }

        [Fact]
        public async Task GetAsync_ShouldReturnContractor_WhenContractorExists()
        {
            // Arrange
            Guid id = new Guid("76B0D656-A448-4A98-B1E0-4BF10093E39E");

            var contractor = new Contractor
            {
                Id = id,
                Name = "ABC Builders",
                Rating = 5
            };

            _repository
                .Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync(contractor);

            // Act
            var result = await _service.GetAsync(id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(id);
            result.Name.Should().Be("ABC Builders");
            result.Rating.Should().Be(5);
        }

        [Fact]
        public async Task GetAsync_ShouldReturnNull_WhenContractorDoesNotExist()
        {
            // Arrange
            var id = Guid.NewGuid();

            _repository
                .Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync((Contractor?)null);

            // Act
            var result = await _service.GetAsync(id);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnMatchingContractors()
        {
            // Arrange
            var contractors = new List<Contractor>
        {
            new Contractor
            {
                Id = Guid.NewGuid(),
                Name = "Elite Builders",
                Rating = 5
            },
            new Contractor
            {
                Id = Guid.NewGuid(),
                Name = "Elite Construction",
                Rating = 4
            }
        };

            _repository
                .Setup(x => x.SearchAsync("Elite"))
                .ReturnsAsync(contractors);

            // Act
            var result = await _service.SearchAsync("Elite");

            // Assert
            result.Should().HaveCount(2);

            result.First().Name.Should().Be("Elite Builders");

            result.Last().Name.Should().Be("Elite Construction");
        }

        [Fact]
        public async Task GetAsync_ShouldUseCache_OnSecondCall()
        {
            // Arrange
            var id = Guid.NewGuid();

            var contractor = new Contractor
            {
                Id = id,
                Name = "ABC Construction",
                Rating = 4
            };

            _repository
                .Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync(contractor);

            // Act
            var firstCall = await _service.GetAsync(id);

            var secondCall = await _service.GetAsync(id);

            // Assert
            firstCall.Should().NotBeNull();
            secondCall.Should().NotBeNull();

            _repository.Verify(
                x => x.GetByIdAsync(id),
                Times.Once);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnEmpty_WhenNoMatchFound()
        {
            // Arrange
            _repository
                .Setup(x => x.SearchAsync("XYZ"))
                .ReturnsAsync(new List<Contractor>());

            // Act
            var result = await _service.SearchAsync("XYZ");

            // Assert
            result.Should().BeEmpty();
        }
    }
}
