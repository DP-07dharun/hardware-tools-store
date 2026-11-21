namespace HardwareToolsStore.API.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Hashed with ASP.NET Core's PasswordHasher (never stored in plain text). Null = no website account.
    public string? PasswordHash { get; set; }

    public List<Order> Orders { get; set; } = new();
}
