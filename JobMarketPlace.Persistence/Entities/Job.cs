using System.ComponentModel.DataAnnotations;

namespace JobMarketPlace.Persistence.Entities
{
    public class Job
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Budget { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public Guid? AcceptedOfferId { get; set; }

        public JobOffer? AcceptedOffer { get; set; }

        public ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
