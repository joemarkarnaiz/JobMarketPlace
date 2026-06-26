using System.ComponentModel.DataAnnotations;

namespace JobMarketPlace.Persistence.Entities
{
    public class JobOffer
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobId { get; set; }

        public Job Job { get; set; } = null!;

        public Guid ContractorId { get; set; }

        public Contractor Contractor { get; set; } = null!;

        public decimal Price { get; set; }

        public bool IsAccepted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
