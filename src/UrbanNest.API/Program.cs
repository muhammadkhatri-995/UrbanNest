using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Listings;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection string user-secrets se aayegi
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found. Set it using dotnet user-secrets.");

// 2. DbContext ko Dependency Injection mein register karo (PostgreSQL ke saath)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 3. Services register karo (interface -> asli class)
builder.Services.AddScoped<IListingService, ListingService>();
builder.Services.AddScoped<IEnquiryService, EnquiryService>();

// 4. Controllers (enums JSON mein text ki shakal mein) aur Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// 5. Errors ke liye standard ProblemDetails format
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 6. Development mein: Swagger on karo aur seed data daalo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Seeder ko ek chhota "scope" chahiye, kyunke DbContext scoped service hai
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(context);
}

// 7. Khali error responses (jaise bina body ka 404) ko bhi ProblemDetails bana do
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();