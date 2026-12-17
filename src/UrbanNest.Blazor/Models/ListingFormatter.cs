using System.Globalization;

namespace UrbanNest.Blazor.Models;

// Display ke liye chhote helpers: price aur "kitni der pehle"
public static class ListingFormatter
{
    // Pakistani format: 28500000 => "PKR 2.85 Crore", 9800000 => "PKR 98 Lakh"
    // Rented properties ki price monthly rent hoti hai.
    public static string Price(PropertyDto property)
    {
        var price = property.Price;
        string text;

        if (price >= 10_000_000m)
        {
            text = $"{Trim(price / 10_000_000m)} Crore";
        }
        else if (price >= 100_000m)
        {
            text = $"{Trim(price / 100_000m)} Lakh";
        }
        else
        {
            text = price.ToString("N0", CultureInfo.InvariantCulture);
        }

        return property.Status == ListingStatus.Rented
            ? $"PKR {text} / month"
            : $"PKR {text}";
    }

    // "Just now", "5 minutes ago", "3 days ago", "2 months ago"
    public static string TimeAgo(DateTime createdAtUtc)
    {
        var span = DateTime.UtcNow - createdAtUtc;

        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
        if (span.TotalDays < 30) return $"{(int)span.TotalDays} days ago";
        if (span.TotalDays < 365) return $"{(int)(span.TotalDays / 30)} months ago";

        return $"{(int)(span.TotalDays / 365)} years ago";
    }

    // 2.50 => "2.5", 98.00 => "98"
    private static string Trim(decimal value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}