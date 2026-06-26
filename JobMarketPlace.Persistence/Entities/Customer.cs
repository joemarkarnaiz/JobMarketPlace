using System.ComponentModel.DataAnnotations;

namespace JobMarketPlace.Persistence.Entities
{
    public class Customer
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
