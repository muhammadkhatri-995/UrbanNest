using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection string user-secrets se aayegi
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found. Set it using dotnet user-secrets.");

// 2. DbContext ko Dependency Injection mein register karo (PostgreSQL ke saath)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 3. Controllers aur Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Development mein: Swagger on karo aur seed data daalo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Seeder ko ek chhota "scope" chahiye, kyunke DbContext scoped service hai
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(context);
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();