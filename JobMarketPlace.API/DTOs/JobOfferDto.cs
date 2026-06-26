namespace JobMarketPlace.API.DTOs
{
    public class JobOfferDto
    {
        public Guid Id { get; set; }

        public Guid JobId { get; set; }

        public Guid ContractorId { get; set; }

        public string ContractorName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsAccepted { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
