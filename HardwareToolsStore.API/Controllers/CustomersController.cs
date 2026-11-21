using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Dtos;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(StoreDbContext db) : ControllerBase
{
    private static CustomerDto ToDto(Customer c) =>
        new() { Id = c.Id, FullName = c.FullName, Email = c.Email, Address = c.Address };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
    {
        var list = await db.Customers.AsNoTracking().OrderBy(c => c.FullName).ToListAsync();
        return Ok(list.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> Get(int id)
    {
        var c = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : Ok(ToDto(c));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerDto input)
    {
        if (await db.Customers.AnyAsync(c => c.Email == input.Email))
            return Conflict(new { message = "A customer with this email already exists." });

        var c = new Customer { FullName = input.FullName.Trim(), Email = input.Email.Trim(), Address = input.Address.Trim() };
        db.Customers.Add(c);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, ToDto(c));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerDto input)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        if (await db.Customers.AnyAsync(x => x.Email == input.Email && x.Id != id))
            return Conflict(new { message = "A customer with this email already exists." });

        c.FullName = input.FullName.Trim();
        c.Email = input.Email.Trim();
        c.Address = input.Address.Trim();
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        if (await db.Orders.AnyAsync(o => o.CustomerId == id))
            return Conflict(new { message = "Cannot delete a customer who has orders." });

        db.Customers.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
