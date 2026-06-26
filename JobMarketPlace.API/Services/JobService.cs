using AutoMapper;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Exceptions;
using JobMarketPlace.API.Services.Interfaces;
using JobMarketPlace.Persistence.Entities;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketPlace.API.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IJobOfferRepository _offerRepository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        private static readonly MemoryCacheEntryOptions CacheOptions = new()
        {
            SlidingExpiration = TimeSpan.FromMinutes(30),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            Size = 1
        };

        public JobService(
            IJobRepository jobRepository,
            ICustomerRepository customerRepository,
            IJobOfferRepository offerRepository,
            IMapper mapper,
            IMemoryCache cache)
        {
            _jobRepository = jobRepository;
            _customerRepository = customerRepository;
            _offerRepository = offerRepository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<IEnumerable<JobDto>> GetOpenJobs()
        {
            const string cacheKey = "jobs:open";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<JobDto>? jobs))
            {
                return jobs!;
            }

            var entities = await _jobRepository.GetOpenJobsAsync();

            jobs = _mapper.Map<IEnumerable<JobDto>>(entities);

            _cache.Set(cacheKey, jobs, CacheOptions);

            return jobs;
        }

        public async Task<JobDto?> GetByIdAsync(Guid id)
        {
            var cacheKey = $"job:{id}";

            if (_cache.TryGetValue(cacheKey, out JobDto? jobDto))
            {
                return jobDto;
            }

            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                return null;

            jobDto = _mapper.Map<JobDto>(job);

            _cache.Set(cacheKey, jobDto, CacheOptions);

            return jobDto;
        }

        public async Task<Guid> CreateAsync(CreateJobDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);

            if (customer == null)
                throw new NotFoundException("Customer not found.");

            var job = _mapper.Map<Job>(dto);

            job.Id = Guid.NewGuid();

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove("jobs:open");

            return job.Id;
        }

        public async Task UpdateAsync(Guid id, UpdateJobDto dto)
        {
            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                throw new NotFoundException("Job not found.");

            job.StartDate = dto.StartDate;
            job.DueDate = dto.DueDate;
            job.Budget = dto.Budget;
            job.Description = dto.Description;

            _jobRepository.Update(job);
            await _jobRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"job:{id}");
            _cache.Remove("jobs:open");
        }

        public async Task DeleteAsync(Guid id)
        {
            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                throw new NotFoundException("Job not found.");

            _jobRepository.Delete(job);
            await _jobRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"job:{id}");
            _cache.Remove("jobs:open");
        }

        public async Task AcceptOffer(Guid jobId, Guid offerId)
        {
            var job = await _jobRepository.GetByIdAsync(jobId);

            if (job == null)
                throw new NotFoundException("Job not found.");

            if (job.AcceptedOfferId != null)
                throw new ConflictException("Job already has an accepted offer.");

            var offer = await _offerRepository.GetByIdAsync(offerId);

            if (offer == null)
                throw new NotFoundException("Offer not found.");

            if (offer.JobId != jobId)
                throw new BadRequestException("Offer does not belong to the specified job.");

            offer.IsAccepted = true;
            job.AcceptedOfferId = offer.Id;

            _offerRepository.Update(offer);
            _jobRepository.Update(job);

            await _jobRepository.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove($"job:{jobId}");
            _cache.Remove("jobs:open");
            _cache.Remove($"joboffers:job:{jobId}");
        }
    }
}