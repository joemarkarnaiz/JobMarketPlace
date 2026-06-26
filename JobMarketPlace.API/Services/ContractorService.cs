using AutoMapper;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Services.Interfaces;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketPlace.API.Services
{
    public class ContractorService : IContractorService
    {
        private readonly IContractorRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        private static readonly MemoryCacheEntryOptions CacheOptions = new()
        {
            SlidingExpiration = TimeSpan.FromMinutes(30),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            Size = 1
        };

        public ContractorService(
            IContractorRepository repository,
            IMapper mapper,
            IMemoryCache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<ContractorDto?> GetAsync(Guid id)
        {
            var cacheKey = $"contractor:{id}";

            if (_cache.TryGetValue(cacheKey, out ContractorDto? contractor))
            {
                return contractor;
            }

            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return null;

            contractor = _mapper.Map<ContractorDto>(entity);

            _cache.Set(cacheKey, contractor, CacheOptions);

            return contractor;
        }

        public async Task<IEnumerable<ContractorDto>> SearchAsync(string search)
        {
            var cacheKey = $"contractor:search:{search.Trim().ToLowerInvariant()}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<ContractorDto>? contractors))
            {
                return contractors!;
            }

            var entities = await _repository.SearchAsync(search);

            contractors = _mapper.Map<IEnumerable<ContractorDto>>(entities);

            _cache.Set(cacheKey, contractors, CacheOptions);

            return contractors;
        }
    }
}