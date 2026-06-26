using AutoMapper;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.Persistence.Entities;

namespace JobMarketPlace.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Customer
            CreateMap<Customer, CustomerDto>();

            // Contractor
            CreateMap<Contractor, ContractorDto>();

            // Job
            CreateMap<Job, JobDto>()
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src =>
                        $"{src.Customer.FirstName} {src.Customer.LastName}"))
                .ForMember(dest => dest.OfferCount,
                    opt => opt.MapFrom(src => src.JobOffers.Count));

            CreateMap<CreateJobDto, Job>();

            CreateMap<UpdateJobDto, Job>();

            // Job Offer
            CreateMap<JobOffer, JobOfferDto>()
                .ForMember(dest => dest.ContractorName,
                    opt => opt.MapFrom(src => src.Contractor.Name));

            CreateMap<CreateJobOfferDto, JobOffer>();

            CreateMap<UpdateJobOfferDto, JobOffer>();
        }
    }
}
