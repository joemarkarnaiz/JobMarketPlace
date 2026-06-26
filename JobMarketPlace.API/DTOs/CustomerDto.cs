namespace JobMarketPlace.API.DTOs
{
    public class CustomerDto
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";
    }
}
