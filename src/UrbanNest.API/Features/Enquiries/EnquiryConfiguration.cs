using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UrbanNest.API.Features.Enquiries;

public class EnquiryConfiguration : IEntityTypeConfiguration<Enquiry>
{
    public void Configure(EntityTypeBuilder<Enquiry> builder)
    {
        builder.ToTable("Enquiries");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BuyerName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.BuyerEmail).IsRequired().HasMaxLength(100);
        builder.Property(e => e.BuyerPhone).IsRequired().HasMaxLength(30);
        builder.Property(e => e.Message).IsRequired().HasMaxLength(2000);
        builder.Property(e => e.Status).HasConversion<string>().IsRequired();
        builder.HasOne(e => e.Property)
            .WithMany()
            .HasForeignKey(e => e.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.CreatedByUserId);
    }
}
