namespace UrbanNest.API.Features.Listings
{
    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // price in pkr
         public decimal Price { get; set; }
        public int Bedrooms { get; set; }

        public int Bathrooms { get; set; }
        // Area in square feet
         public int AreasqFt { get; set; }

        public PropertyType PropertyType { get; set; }
        public ListingStatus Status { get; set; }

        public string? ImageUrl  { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;




    }
}
