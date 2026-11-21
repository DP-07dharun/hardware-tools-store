using HardwareToolsStore.API.Data;
using HardwareToolsStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(StoreDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetAll() =>
        Ok(await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> Get(int id)
    {
        var category = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return category is null ? NotFound() : Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create(Category input)
    {
        if (await db.Categories.AnyAsync(c => c.Name == input.Name))
            return Conflict(new { message = "A category with this name already exists." });

        var category = new Category { Name = input.Name.Trim() };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category input)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        if (await db.Categories.AnyAsync(c => c.Name == input.Name && c.Id != id))
            return Conflict(new { message = "A category with this name already exists." });

        category.Name = input.Name.Trim();
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        if (await db.Products.AnyAsync(p => p.CategoryId == id))
            return Conflict(new { message = "Cannot delete a category that still contains products." });

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
