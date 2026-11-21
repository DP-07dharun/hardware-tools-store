using System.Linq.Expressions;
using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Dtos;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(StoreDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Product, ProductDto>> ToDto = p => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        CategoryId = p.CategoryId,
        CategoryName = p.Category!.Name,
        ImageUrl = p.ImageUrl
    };

    // GET api/products?categoryId=1&search=drill
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] int? categoryId, [FromQuery] string? search)
    {
        var query = db.Products.AsNoTracking().AsQueryable();
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        return Ok(await query.OrderBy(p => p.Name).Select(ToDto).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var dto = await db.Products.AsNoTracking().Where(p => p.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductDto input)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            return BadRequest(new { message = "The selected category does not exist." });

        var product = new Product
        {
            Name = input.Name.Trim(),
            Description = input.Description ?? string.Empty,
            Price = input.Price,
            StockQuantity = input.StockQuantity,
            CategoryId = input.CategoryId,
            ImageUrl = input.ImageUrl?.Trim() ?? string.Empty
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var dto = await db.Products.AsNoTracking().Where(p => p.Id == product.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = product.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductDto input)
    {
        if (id != input.Id) return BadRequest(new { message = "Id mismatch." });
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            return BadRequest(new { message = "The selected category does not exist." });

        product.Name = input.Name.Trim();
        product.Description = input.Description ?? string.Empty;
        product.Price = input.Price;
        product.StockQuantity = input.StockQuantity;
        product.CategoryId = input.CategoryId;
        product.ImageUrl = input.ImageUrl?.Trim() ?? string.Empty;

        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "This product was modified by someone else. Please reload and try again." });
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (await db.OrderItems.AnyAsync(i => i.ProductId == id))
            return Conflict(new { message = "Cannot delete a product that appears in existing orders. Set its stock to 0 instead." });

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
