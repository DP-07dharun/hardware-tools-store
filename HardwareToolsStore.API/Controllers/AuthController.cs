using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Dtos;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Controllers;

/// <summary>Customer accounts: registration and login. Passwords are stored only as salted hashes.</summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController(StoreDbContext db, IPasswordHasher<Customer> hasher) : ControllerBase
{
    private static CustomerDto ToDto(Customer c) =>
        new() { Id = c.Id, FullName = c.FullName, Email = c.Email, Address = c.Address };

    // POST api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<CustomerDto>> Register(RegisterDto input)
    {
        var email = input.Email.Trim();
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Email == email);

        if (customer?.PasswordHash is not null)
            return Conflict(new { message = "An account with this email already exists. Please log in." });

        if (customer is null)
        {
            customer = new Customer { Email = email };
            db.Customers.Add(customer);
        }
        // An existing customer without an account (e.g. created by an admin) can claim it by registering.
        customer.FullName = input.FullName.Trim();
        customer.Address = input.Address.Trim();
        customer.PasswordHash = hasher.HashPassword(customer, input.Password);

        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(CustomersController.Get), "Customers", new { id = customer.Id }, ToDto(customer));
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<CustomerDto>> Login(LoginDto input)
    {
        var email = input.Email.Trim();
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Email == email);
        if (customer?.PasswordHash is null)
            return Unauthorized(new { message = "Invalid email or password." });

        var result = hasher.VerifyHashedPassword(customer, customer.PasswordHash, input.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password." });

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            customer.PasswordHash = hasher.HashPassword(customer, input.Password);
            await db.SaveChangesAsync();
        }
        return Ok(ToDto(customer));
    }
}
