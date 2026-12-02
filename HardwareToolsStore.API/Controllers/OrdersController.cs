using System.Linq.Expressions;
using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Dtos;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(StoreDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Order, OrderDto>> ToDto = o => new OrderDto
    {
        Id = o.Id,
        OrderDate = o.OrderDate,
        TotalAmount = o.TotalAmount,
        DeliveredAt = o.DeliveredAt,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer!.FullName,
        Email = o.Customer!.Email,
        Address = o.Customer!.Address,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product!.Name,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList()
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll([FromQuery] int? customerId)
    {
        var query = db.Orders.AsNoTracking().AsQueryable();
        if (customerId.HasValue) query = query.Where(o => o.CustomerId == customerId.Value);
        return Ok(await query.OrderByDescending(o => o.OrderDate).Select(ToDto).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id)
    {
        var dto = await db.Orders.AsNoTracking().Where(o => o.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return dto is null ? NotFound() : Ok(dto);
    }

    // POST api/orders : checkout. Creates Customer (if new), Order, OrderItems and decrements stock
    // in ONE SaveChanges call = ONE database transaction.
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto input)
    {
        var lines = input.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var ids = lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                return BadRequest(new { message = $"Product {line.ProductId} does not exist." });
            if (product.StockQuantity < line.Quantity)
                return Conflict(new { message = $"Not enough stock for '{product.Name}' (available: {product.StockQuantity})." });
        }

        var email = input.Email.Trim();
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Email == email);
        if (customer is null)
        {
            customer = new Customer { FullName = input.FullName.Trim(), Email = email, Address = input.Address.Trim() };
            db.Customers.Add(customer);
        }
        else
        {
            customer.FullName = input.FullName.Trim();
            customer.Address = input.Address.Trim();
        }

        var order = new Order { OrderDate = DateTime.UtcNow, Customer = customer };
        foreach (var line in lines)
        {
            var product = products[line.ProductId];
            product.StockQuantity -= line.Quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = product.Price // price snapshot at purchase time
            });
        }
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        db.Orders.Add(order);

        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Stock changed while you were checking out. Please review your cart and try again." });
        }

        var dto = await db.Orders.AsNoTracking().Where(o => o.Id == order.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = order.Id }, dto);
    }

    // POST api/orders/5/deliver : the administrator marks the order as delivered
    [HttpPost("{id:int}/deliver")]
    public async Task<IActionResult> Deliver(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return NotFound();
        if (order.DeliveredAt is not null)
            return Conflict(new { message = $"Order #{id} has already been delivered." });

        order.DeliveredAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/orders/5 : cancels the order and puts the stock back
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        if (order.DeliveredAt is not null)
            return Conflict(new { message = "A delivered order cannot be cancelled." });

        foreach (var item in order.Items)
            if (item.Product is not null) item.Product.StockQuantity += item.Quantity;

        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
