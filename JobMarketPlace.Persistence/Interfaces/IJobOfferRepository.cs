using JobMarketPlace.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobMarketPlace.Persistence.Interfaces
{
    public interface IJobOfferRepository : IRepository<JobOffer>
    {
        Task<IEnumerable<JobOffer>> GetByJobAsync(Guid jobId);
    }
}
