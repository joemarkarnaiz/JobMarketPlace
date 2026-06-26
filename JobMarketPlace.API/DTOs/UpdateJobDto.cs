namespace JobMarketPlace.API.DTOs
{
    public class UpdateJobDto
    {
        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Budget { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
