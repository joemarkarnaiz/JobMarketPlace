namespace JobMarketPlace.API.DTOs
{
    public class JobDto
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Budget { get; set; }

        public string Description { get; set; } = string.Empty;

        public Guid? AcceptedOfferId { get; set; }

        public int OfferCount { get; set; }
    }
}
