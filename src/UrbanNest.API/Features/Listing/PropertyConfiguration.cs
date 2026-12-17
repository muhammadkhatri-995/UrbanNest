using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace UrbanNest.API.Features.Listings
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Title).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(1000);
            builder.Property(p => p.City).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Address).IsRequired().HasMaxLength(200);
            builder.Property(p => p.ImageUrl).HasMaxLength(500);
            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.Property(p => p.PropertyType)
             .HasConversion<string>()
             .HasMaxLength(30);

            builder.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            // City filter tez chale, is liye index
            builder.HasIndex(p => p.City);
        }
    }
}
