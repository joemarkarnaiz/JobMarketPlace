using AutoMapper;
using FluentAssertions;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Mapping;
using JobMarketPlace.API.Services;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace JobMarketplace.Tests.Services;

public class JobOfferServiceTests
{
    private static readonly Guid JobId =
        Guid.Parse("E3965EF4-3EE2-494D-B80C-A1586208DEA5");

    private static readonly Guid ContractorId =
        Guid.Parse("76B0D656-A448-4A98-B1E0-4BF10093E39E");

    private readonly Mock<IJobOfferRepository> _offerRepository;
    private readonly Mock<IJobRepository> _jobRepository;
    private readonly Mock<IContractorRepository> _contractorRepository;
    private readonly IMapper _mapper;
    private readonly JobOfferService _service;

    public JobOfferServiceTests()
    {
        _offerRepository = new Mock<IJobOfferRepository>();
        _jobRepository = new Mock<IJobRepository>();
        _contractorRepository = new Mock<IContractorRepository>();

        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        _mapper = configuration.CreateMapper();
        var cache = new MemoryCache(new MemoryCacheOptions());

        _service = new JobOfferService(
            _offerRepository.Object,
            _jobRepository.Object,
            _contractorRepository.Object,
            _mapper,
            cache);
    }

    [Fact]
    public async Task GetByJobAsync_ShouldReturnOffers()
    {
        // Arrange
        _offerRepository
            .Setup(x => x.GetByJobAsync(JobId))
            .ReturnsAsync(new List<JobOffer>
            {
                new JobOffer
                {
                    Id = Guid.NewGuid(),
                    JobId = JobId,
                    ContractorId = ContractorId,
                    Price = 4500,
                    Contractor = new Contractor
                    {
                        Id = ContractorId,
                        Name = "ABC Builders",
                        Rating = 5
                    }
                }
            });

        // Act
        var result = await _service.GetByJobAsync(JobId);

        // Assert
        result.Should().HaveCount(1);

        result.First().Price.Should().Be(4500);

        result.First().ContractorName.Should().Be("ABC Builders");
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteOffer()
    {
        // Arrange
        var offerId = Guid.NewGuid();

        var offer = new JobOffer
        {
            Id = offerId,
            JobId = JobId,
            ContractorId = ContractorId
        };

        _offerRepository
            .Setup(x => x.GetByIdAsync(offerId))
            .ReturnsAsync(offer);

        // Act
        await _service.DeleteAsync(offerId);

        // Assert
        _offerRepository.Verify(
            x => x.Delete(offer),
            Times.Once);

        _offerRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }
}