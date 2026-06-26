namespace JobMarketPlace.API.DTOs
{
    public class CreateJobDto
    {
        public Guid CustomerId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Budget { get; set; }

        public string Description { get; set; } = "";
    }
}
