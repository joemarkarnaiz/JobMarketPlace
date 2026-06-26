using AutoMapper;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Services.Interfaces;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketPlace.API.Services
{
    public class JobOfferService : IJobOfferService
    {
        private readonly IJobOfferRepository _offerRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IContractorRepository _contractorRepository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        private static readonly MemoryCacheEntryOptions CacheOptions = new()
        {
            SlidingExpiration = TimeSpan.FromMinutes(30),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            Size = 1
        };

        public JobOfferService(
            IJobOfferRepository offerRepository,
            IJobRepository jobRepository,
            IContractorRepository contractorRepository,
            IMapper mapper,
            IMemoryCache cache)
        {
            _offerRepository = offerRepository;
            _jobRepository = jobRepository;
            _contractorRepository = contractorRepository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<Guid> CreateAsync(CreateJobOfferDto dto)
        {
            var job = await _jobRepository.GetByIdAsync(dto.JobId);

            if (job == null)
                throw new Exception("Job not found.");

            if (job.AcceptedOfferId != null)
                throw new Exception("Job is already closed.");

            var contractor = await _contractorRepository.GetByIdAsync(dto.ContractorId);

            if (contractor == null)
                throw new Exception("Contractor not found.");

            var offer = _mapper.Map<JobOffer>(dto);

            await _offerRepository.AddAsync(offer);
            await _offerRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"joboffers:job:{dto.JobId}");

            return offer.Id;
        }

        public async Task<IEnumerable<JobOfferDto>> GetByJobAsync(Guid jobId)
        {
            var cacheKey = $"joboffers:job:{jobId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<JobOfferDto>? offers))
            {
                return offers!;
            }

            var entities = await _offerRepository.GetByJobAsync(jobId);

            offers = _mapper.Map<IEnumerable<JobOfferDto>>(entities);

            _cache.Set(cacheKey, offers, CacheOptions);

            return offers;
        }

        public async Task UpdateAsync(Guid id, UpdateJobOfferDto dto)
        {
            var offer = await _offerRepository.GetByIdAsync(id);

            if (offer == null)
                throw new Exception("Offer not found.");

            if (offer.IsAccepted)
                throw new Exception("Accepted offer cannot be updated.");

            offer.Price = dto.Price;

            _offerRepository.Update(offer);

            await _offerRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"joboffers:job:{offer.JobId}");
        }

        public async Task DeleteAsync(Guid id)
        {
            var offer = await _offerRepository.GetByIdAsync(id);

            if (offer == null)
                throw new Exception("Offer not found.");

            if (offer.IsAccepted)
                throw new Exception("Accepted offer cannot be deleted.");

            var jobId = offer.JobId;

            _offerRepository.Delete(offer);

            await _offerRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"joboffers:job:{jobId}");
        }
    }
}