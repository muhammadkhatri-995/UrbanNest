using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Identity;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher<User>? passwordHasher = null,
        IConfiguration? configuration = null)
    {
        var now = DateTime.UtcNow;

        // 1. Properties seed karo agar table khali ho
        if (!await context.Properties.AnyAsync())
        {

        // Har property ka CreatedAt alag ho, is liye daysAgo use kar rahe hain
        var properties = new List<Property>
        {
            // ---------- Karachi ----------
            new() { Title = "Modern 3 Bed Apartment in Clifton", Description = "Sea-facing apartment with a spacious lounge, modular kitchen, covered parking and 24/7 security. Walking distance to Clifton Beach.", City = "Karachi", Address = "Block 5, Clifton", Price = 28500000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 1850, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-2) },
            new() { Title = "Luxury Villa in DHA Phase 6", Description = "Brand new 500 sq yd villa with a private garden, home theatre, servant quarters and a double-height lounge.", City = "Karachi", Address = "Khayaban-e-Shamsheer, DHA Phase 6", Price = 145000000, Bedrooms = 5, Bathrooms = 6, AreasqFt = 4500, PropertyType = PropertyType.Villa, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-5) },
            new() { Title = "Affordable 2 Bed Flat in Gulshan-e-Iqbal", Description = "Well-maintained flat in a secure building with lift, generator backup and nearby markets and schools.", City = "Karachi", Address = "Block 13-D, Gulshan-e-Iqbal", Price = 9800000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 1100, PropertyType = PropertyType.Apartment, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-9) },
            new() { Title = "Commercial Shop on Tariq Road", Description = "Ground floor corner shop on a busy commercial street with high foot traffic. Ideal for retail.", City = "Karachi", Address = "Tariq Road, PECHS", Price = 42000000, Bedrooms = 0, Bathrooms = 1, AreasqFt = 650, PropertyType = PropertyType.Commercial, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-14) },
            new() { Title = "Spacious 240 Sq Yd House in North Nazimabad", Description = "Double-storey house with 4 bedrooms, a large lawn and a separate guest room. Quiet and well-planned block.", City = "Karachi", Address = "Block H, North Nazimabad", Price = 38000000, Bedrooms = 4, Bathrooms = 4, AreasqFt = 2400, PropertyType = PropertyType.House, Status = ListingStatus.Sold, ImageUrl = "https://images.unsplash.com/photo-1568605114967-8130f3a36994?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-30) },
            new() { Title = "Rental Apartment near Do Talwar", Description = "Furnished 2 bed apartment on a high floor with a city view. Available for long-term rent.", City = "Karachi", Address = "Clifton Block 2", Price = 150000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 1300, PropertyType = PropertyType.Apartment, Status = ListingStatus.Rented, ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-21) },
            new() { Title = "Residential Plot in Bahria Town Karachi", Description = "Level 250 sq yd plot in Precinct 10, close to the main boulevard. All utilities available.", City = "Karachi", Address = "Precinct 10, Bahria Town", Price = 11500000, Bedrooms = 0, Bathrooms = 0, AreasqFt = 2250, PropertyType = PropertyType.Plot, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-12) },

            // ---------- Lahore ----------
            new() { Title = "Elegant 1 Kanal House in DHA Phase 5", Description = "Modern design 1 kanal house with 5 bedrooms, a basement, a lawn and a car porch for 4 vehicles.", City = "Lahore", Address = "Block K, DHA Phase 5", Price = 165000000, Bedrooms = 5, Bathrooms = 6, AreasqFt = 5400, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-1) },
            new() { Title = "Luxury Apartment in Gulberg III", Description = "High-rise apartment with gym, rooftop pool and concierge service in the heart of Gulberg.", City = "Lahore", Address = "Main Boulevard, Gulberg III", Price = 52000000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 2100, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-4) },
            new() { Title = "10 Marla House in Johar Town", Description = "Neat and clean 10 marla house with 4 bedrooms, tiled flooring and a spacious drawing room.", City = "Lahore", Address = "Block C, Johar Town", Price = 47500000, Bedrooms = 4, Bathrooms = 4, AreasqFt = 2700, PropertyType = PropertyType.House, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-8) },
            new() { Title = "Commercial Plaza Floor in Model Town", Description = "Full floor office space with a dedicated entrance, parking and a backup generator.", City = "Lahore", Address = "Link Road, Model Town", Price = 78000000, Bedrooms = 0, Bathrooms = 2, AreasqFt = 3200, PropertyType = PropertyType.Commercial, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-16) },
            new() { Title = "Budget Flat in Wapda Town", Description = "2 bed flat on the first floor, ideal for small families. Close to the main market and a park.", City = "Lahore", Address = "Phase 1, Wapda Town", Price = 8200000, Bedrooms = 2, Bathrooms = 1, AreasqFt = 950, PropertyType = PropertyType.Apartment, Status = ListingStatus.Sold, ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-40) },
            new() { Title = "Modern Villa in Bahria Town Lahore", Description = "Contemporary 1 kanal villa with a swimming pool, smart lighting and a landscaped garden.", City = "Lahore", Address = "Sector C, Bahria Town", Price = 98000000, Bedrooms = 5, Bathrooms = 5, AreasqFt = 4800, PropertyType = PropertyType.Villa, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-6) },
            new() { Title = "5 Marla Plot in Lake City", Description = "Corner 5 marla plot with possession available, near the central park and the main gate.", City = "Lahore", Address = "Sector M-7, Lake City", Price = 9500000, Bedrooms = 0, Bathrooms = 0, AreasqFt = 1125, PropertyType = PropertyType.Plot, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-19) },

            // ---------- Islamabad ----------
            new() { Title = "Margalla View Apartment in F-11", Description = "3 bed apartment with a Margalla Hills view, a large balcony and a covered parking slot.", City = "Islamabad", Address = "Markaz, F-11", Price = 62000000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 2000, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1515263487990-61b07816b324?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-3) },
            new() { Title = "Luxury House in E-7", Description = "Classic double-unit house on a wide road with a large lawn, 6 bedrooms and a separate servant block.", City = "Islamabad", Address = "Street 12, E-7", Price = 320000000, Bedrooms = 6, Bathrooms = 7, AreasqFt = 7200, PropertyType = PropertyType.House, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-11) },
            new() { Title = "Farmhouse Villa in Chak Shahzad", Description = "4 kanal farmhouse with fruit trees, a guest cottage and a tube well. Peaceful weekend retreat.", City = "Islamabad", Address = "Chak Shahzad Road", Price = 185000000, Bedrooms = 4, Bathrooms = 5, AreasqFt = 6000, PropertyType = PropertyType.Villa, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-7) },
            new() { Title = "Office Space in Blue Area", Description = "Prime location office on the 5th floor with a reception area, 3 cabins and a conference room.", City = "Islamabad", Address = "Jinnah Avenue, Blue Area", Price = 95000000, Bedrooms = 0, Bathrooms = 2, AreasqFt = 2800, PropertyType = PropertyType.Commercial, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1497366811353-6870744d04b2?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-22) },
            new() { Title = "Rental Apartment in Bahria Enclave", Description = "2 bed furnished apartment in a gated community with a mosque, park and a community centre.", City = "Islamabad", Address = "Sector C, Bahria Enclave", Price = 85000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 1050, PropertyType = PropertyType.Apartment, Status = ListingStatus.Rented, ImageUrl = "https://images.unsplash.com/photo-1493809842364-78817add7ffb?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-25) },
            new() { Title = "1 Kanal Plot in DHA Phase 2", Description = "Prime 1 kanal plot on a 60 ft road, ready for construction. Utilities are already available.", City = "Islamabad", Address = "Sector J, DHA Phase 2", Price = 42000000, Bedrooms = 0, Bathrooms = 0, AreasqFt = 4500, PropertyType = PropertyType.Plot, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-13) },

            // ---------- Hyderabad ----------
            new() { Title = "Family House in Latifabad Unit 7", Description = "Well-built 200 sq yd house with 4 bedrooms, a large courtyard and tiled floors throughout.", City = "Hyderabad", Address = "Unit 7, Latifabad", Price = 18500000, Bedrooms = 4, Bathrooms = 3, AreasqFt = 2000, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-2) },
            new() { Title = "Modern Flat near Qasimabad Main Road", Description = "2 bed flat in a new building with an elevator and a dedicated parking space.", City = "Hyderabad", Address = "Qasimabad", Price = 7200000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 1000, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-10) },
            new() { Title = "Commercial Shop on Auto Bhan Road", Description = "Ground floor shop with a mezzanine on a busy road. Suitable for a showroom or a pharmacy.", City = "Hyderabad", Address = "Auto Bhan Road", Price = 14000000, Bedrooms = 0, Bathrooms = 1, AreasqFt = 500, PropertyType = PropertyType.Commercial, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-17) },
            new() { Title = "Residential Plot in Hussainabad", Description = "Plot of 120 sq yd on a 40 ft road in a developed neighbourhood. Clear title documents.", City = "Hyderabad", Address = "Hussainabad", Price = 6500000, Bedrooms = 0, Bathrooms = 0, AreasqFt = 1080, PropertyType = PropertyType.Plot, Status = ListingStatus.Sold, ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-35) },
            new() { Title = "Bungalow in Hyderabad Cantt", Description = "Spacious bungalow on 400 sq yd with a big garden, 5 bedrooms and a quiet neighbourhood.", City = "Hyderabad", Address = "Cantonment Area", Price = 52000000, Bedrooms = 5, Bathrooms = 4, AreasqFt = 3600, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1568605114967-8130f3a36994?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-20) },

            // ---------- Rawalpindi ----------
            new() { Title = "3 Bed House in Bahria Town Phase 4", Description = "Newly built 8 marla house with a modern kitchen, car porch and a rooftop terrace.", City = "Rawalpindi", Address = "Phase 4, Bahria Town", Price = 34500000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 2200, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-3) },
            new() { Title = "Apartment near Saddar Metro", Description = "Compact 2 bed apartment with easy access to the Metro Bus and Saddar Bazaar.", City = "Rawalpindi", Address = "Saddar", Price = 12500000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 1050, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-15) },
            new() { Title = "Commercial Building on Murree Road", Description = "4 storey commercial building with a basement and an elevator. Strong rental income potential.", City = "Rawalpindi", Address = "Murree Road", Price = 210000000, Bedrooms = 0, Bathrooms = 6, AreasqFt = 9000, PropertyType = PropertyType.Commercial, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-26) },
            new() { Title = "Rental House in Satellite Town", Description = "Clean 3 bed upper portion with a separate entrance and a gas connection.", City = "Rawalpindi", Address = "Block B, Satellite Town", Price = 65000, Bedrooms = 3, Bathrooms = 2, AreasqFt = 1600, PropertyType = PropertyType.House, Status = ListingStatus.Rented, ImageUrl = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-28) },

            // ---------- Faisalabad ----------
            new() { Title = "10 Marla House in Citi Housing", Description = "Modern 10 marla house with 4 bedrooms, a double-height lounge and a lawn.", City = "Faisalabad", Address = "Block A, Citi Housing", Price = 36000000, Bedrooms = 4, Bathrooms = 4, AreasqFt = 2700, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-5) },
            new() { Title = "Shop in D Ground Market", Description = "Ground floor shop in a busy market, perfect for a clothing or electronics business.", City = "Faisalabad", Address = "D Ground", Price = 25000000, Bedrooms = 0, Bathrooms = 1, AreasqFt = 400, PropertyType = PropertyType.Commercial, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-18) },
            new() { Title = "Apartment in Gulberg Faisalabad", Description = "3 bed apartment on the 3rd floor with a lift, a generator and a covered parking slot.", City = "Faisalabad", Address = "Gulberg Colony", Price = 15500000, Bedrooms = 3, Bathrooms = 2, AreasqFt = 1400, PropertyType = PropertyType.Apartment, Status = ListingStatus.Sold, ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-45) },

            // ---------- Multan ----------
            new() { Title = "Corner House in Bosan Road", Description = "Corner 1 kanal house with 5 bedrooms, a big lawn and a separate guest portion.", City = "Multan", Address = "Bosan Road", Price = 58000000, Bedrooms = 5, Bathrooms = 5, AreasqFt = 4500, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-4) },
            new() { Title = "Plot in Wapda Town Multan", Description = "10 marla plot in a well-developed society with wide roads and street lights.", City = "Multan", Address = "Phase 2, Wapda Town", Price = 13500000, Bedrooms = 0, Bathrooms = 0, AreasqFt = 2250, PropertyType = PropertyType.Plot, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-23) },
            new() { Title = "2 Bed Apartment on Nishtar Road", Description = "Compact apartment close to hospitals and schools, with 24 hour water supply.", City = "Multan", Address = "Nishtar Road", Price = 6800000, Bedrooms = 2, Bathrooms = 2, AreasqFt = 900, PropertyType = PropertyType.Apartment, Status = ListingStatus.Pending, ImageUrl = "https://images.unsplash.com/photo-1515263487990-61b07816b324?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-27) },

            // ---------- Peshawar ----------
            new() { Title = "Villa in Hayatabad Phase 3", Description = "Stylish villa with 5 bedrooms, a landscaped garden and a drawing room with a fireplace.", City = "Peshawar", Address = "Phase 3, Hayatabad", Price = 72000000, Bedrooms = 5, Bathrooms = 5, AreasqFt = 4200, PropertyType = PropertyType.Villa, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-6) },
            new() { Title = "Commercial Office in University Road", Description = "First floor office space with a lift, near Peshawar University. Great for a consultancy.", City = "Peshawar", Address = "University Road", Price = 31000000, Bedrooms = 0, Bathrooms = 2, AreasqFt = 1800, PropertyType = PropertyType.Commercial, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-24) },

            // ---------- Quetta ----------
            new() { Title = "Family House in Satellite Town Quetta", Description = "Solid 3 bedroom house with a big yard, gas heating and a car porch.", City = "Quetta", Address = "Satellite Town", Price = 24000000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 2400, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1497366811353-6870744d04b2?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-8) },

            // ---------- Sialkot ----------
            new() { Title = "Modern House in Cantt Sialkot", Description = "Well-designed 7 marla house with 3 bedrooms, a modern kitchen and a front lawn.", City = "Sialkot", Address = "Sialkot Cantt", Price = 27500000, Bedrooms = 3, Bathrooms = 3, AreasqFt = 1900, PropertyType = PropertyType.House, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1493809842364-78817add7ffb?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-9) },

            // ---------- Gujranwala ----------
            new() { Title = "Apartment in Satellite Town Gujranwala", Description = "3 bed apartment on the 2nd floor in a secure building with a generator and a lift.", City = "Gujranwala", Address = "Satellite Town", Price = 11500000, Bedrooms = 3, Bathrooms = 2, AreasqFt = 1250, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-12) },

            // ---------- Extra properties ----------
            new() { Title = "Penthouse in Clifton Block 8", Description = "Duplex penthouse with a private terrace, a jacuzzi and a panoramic view of the city.", City = "Karachi", Address = "Block 8, Clifton", Price = 95000000, Bedrooms = 4, Bathrooms = 4, AreasqFt = 3200, PropertyType = PropertyType.Apartment, Status = ListingStatus.Available, ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-1) },
            new() { Title = "Rental Villa in DHA Phase 4", Description = "Fully furnished villa with a pool, available for corporate or family rent.", City = "Lahore", Address = "Block DD, DHA Phase 4", Price = 450000, Bedrooms = 4, Bathrooms = 5, AreasqFt = 4000, PropertyType = PropertyType.Villa, Status = ListingStatus.Rented, ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=800&q=80", CreatedAt = now.AddDays(-33) }
        };

        await context.Properties.AddRangeAsync(properties);
        await context.SaveChangesAsync();
        }
        else
        {
            // Purani picsum.photos URLs ko real-estate property images se update karo
            var legacyProperties = await context.Properties
                .Where(p => p.ImageUrl != null && p.ImageUrl.Contains("picsum.photos"))
                .OrderBy(p => p.Id)
                .ToListAsync();

            if (legacyProperties.Count > 0)
            {
                string[] propertyPhotos =
                [
                    "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1568605114967-8130f3a36994?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1515263487990-61b07816b324?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1497366811353-6870744d04b2?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1493809842364-78817add7ffb?auto=format&fit=crop&w=800&q=80"
                ];

                for (var i = 0; i < legacyProperties.Count; i++)
                {
                    legacyProperties[i].ImageUrl = propertyPhotos[i % propertyPhotos.Length];
                }

                await context.SaveChangesAsync();
            }
        }

        // 2. Development sample users (Admin & Agent) seed karo agar table khali ho
        if (passwordHasher is not null && configuration is not null && !await context.Users.AnyAsync())
        {
            var adminPassword = configuration["SeedSettings:AdminPassword"];
            var agentPassword = configuration["SeedSettings:AgentPassword"];

            if (!string.IsNullOrWhiteSpace(adminPassword) && !string.IsNullOrWhiteSpace(agentPassword))
            {
                var admin = new User
                {
                    FullName = "UrbanNest Admin",
                    Email = "admin@urbannest.local",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = now.AddDays(-30)
                };
                admin.PasswordHash = passwordHasher.HashPassword(admin, adminPassword);

                var agent = new User
                {
                    FullName = "Ali Raza (Agent)",
                    Email = "agent@urbannest.local",
                    Role = UserRole.Agent,
                    IsActive = true,
                    CreatedAt = now.AddDays(-20)
                };
                agent.PasswordHash = passwordHasher.HashPassword(agent, agentPassword);

                await context.Users.AddRangeAsync(admin, agent);
                await context.SaveChangesAsync();
            }
        }

        // 3. Sample enquiries seed karo agar table khali ho
        if (!await context.Enquiries.AnyAsync())
        {
            var sampleProperties = await context.Properties
                .OrderBy(p => p.Id)
                .Take(5)
                .ToListAsync();

            var agentUser = await context.Users
                .FirstOrDefaultAsync(u => u.Role == UserRole.Agent);

            if (sampleProperties.Count > 0)
            {
                var enquiries = new List<Enquiry>
                {
                    new()
                    {
                        PropertyId = sampleProperties[0].Id,
                        CreatedByUserId = agentUser?.Id,
                        BuyerName = "Tariq Mahmood",
                        BuyerEmail = "tariq.mahmood@sample.test",
                        BuyerPhone = "+92 300 4123456",
                        Message = "Buyer wants to schedule a family visit this weekend and asked about parking availability.",
                        Status = EnquiryStatus.pending,
                        CreatedAt = now.AddHours(-6)
                    },
                    new()
                    {
                        PropertyId = sampleProperties[Math.Min(1, sampleProperties.Count - 1)].Id,
                        CreatedByUserId = agentUser?.Id,
                        BuyerName = "Ayesha Siddiqui",
                        BuyerEmail = "ayesha.s@sample.test",
                        BuyerPhone = "+92 321 9876543",
                        Message = "Interested in the villa. Requested payment plan options and possession timeline.",
                        Status = EnquiryStatus.contracted,
                        CreatedAt = now.AddDays(-1)
                    },
                    new()
                    {
                        PropertyId = sampleProperties[Math.Min(2, sampleProperties.Count - 1)].Id,
                        CreatedByUserId = agentUser?.Id,
                        BuyerName = "Hamza Qureshi",
                        BuyerEmail = "hamza.qureshi@sample.test",
                        BuyerPhone = "+92 333 5551234",
                        Message = "Looking for a 2-bed flat for immediate move-in. Confirmed budget matches asking price.",
                        Status = EnquiryStatus.pending,
                        CreatedAt = now.AddDays(-2)
                    },
                    new()
                    {
                        PropertyId = sampleProperties[Math.Min(3, sampleProperties.Count - 1)].Id,
                        CreatedByUserId = agentUser?.Id,
                        BuyerName = "Sana Farooq",
                        BuyerEmail = "sana.farooq@sample.test",
                        BuyerPhone = "+92 345 7788990",
                        Message = "Commercial shop enquiry for a boutique showroom. Deal finalized after second visit.",
                        Status = EnquiryStatus.closed,
                        CreatedAt = now.AddDays(-5)
                    }
                };

                await context.Enquiries.AddRangeAsync(enquiries);
                await context.SaveChangesAsync();
            }
        }
    }
}