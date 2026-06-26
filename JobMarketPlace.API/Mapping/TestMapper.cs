using AutoMapper;

namespace JobMarketPlace.API.Mapping
{
    public static class TestMapper
    {
        public static IMapper Create()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            return config.CreateMapper();
        }
    }
}
