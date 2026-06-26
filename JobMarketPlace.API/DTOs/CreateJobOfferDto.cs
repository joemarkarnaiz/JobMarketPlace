namespace JobMarketPlace.API.DTOs
{
    public class CreateJobOfferDto
    {
        public Guid JobId { get; set; }

        public Guid ContractorId { get; set; }

        public decimal Price { get; set; }
    }
}
