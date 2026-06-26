using System.ComponentModel.DataAnnotations;

namespace JobMarketPlace.Persistence.Entities
{
    public class Contractor
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        public ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
    }
}
