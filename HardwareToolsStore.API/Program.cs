using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreDb")));
builder.Services.AddScoped<IPasswordHasher<Customer>, PasswordHasher<Customer>>();

var app = builder.Build();

// Code First: apply any pending EF Core migrations (creates the database on first run).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
    db.Database.Migrate();

    // Demo customer account (configured in appsettings.Development.json) so the site can be tried right away.
    var demo = app.Configuration.GetSection("DemoCustomer");
    var demoEmail = demo["Email"];
    if (!string.IsNullOrWhiteSpace(demoEmail) && !db.Customers.Any(c => c.Email == demoEmail))
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Customer>>();
        var customer = new Customer { FullName = demo["FullName"] ?? "Demo Customer", Email = demoEmail, Address = demo["Address"] ?? "" };
        customer.PasswordHash = hasher.HashPassword(customer, demo["Password"]!);
        db.Customers.Add(customer);
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
