using JobMarketPlace.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobMarketPlace.Persistence.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<IEnumerable<Customer>> SearchAsync(string search);
    }
}
