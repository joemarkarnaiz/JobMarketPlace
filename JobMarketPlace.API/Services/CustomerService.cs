using AutoMapper;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Services.Interfaces;
using JobMarketPlace.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketPlace.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        private static readonly MemoryCacheEntryOptions CacheOptions = new()
        {
            SlidingExpiration = TimeSpan.FromMinutes(30),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            Size = 1
        };

        public CustomerService(
            ICustomerRepository repository,
            IMapper mapper,
            IMemoryCache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<CustomerDto?> GetAsync(Guid id)
        {
            var cacheKey = $"customer:{id}";

            if (_cache.TryGetValue(cacheKey, out CustomerDto? customer))
            {
                return customer;
            }

            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
            {
                return null;
            }

            customer = _mapper.Map<CustomerDto>(entity);

            _cache.Set(cacheKey, customer, CacheOptions);

            return customer;
        }

        public async Task<IEnumerable<CustomerDto>> SearchAsync(string search)
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            var cacheKey = $"customer:search:{normalizedSearch}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<CustomerDto>? customers))
            {
                return customers!;
            }

            var entities = await _repository.SearchAsync(search);

            customers = _mapper.Map<IEnumerable<CustomerDto>>(entities);

            _cache.Set(cacheKey, customers, CacheOptions);

            return customers;
        }
    }
}