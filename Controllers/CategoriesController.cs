using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProWeb.Data;
using StockProWeb.Models;

namespace StockProWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public CategoriesController(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var categories = await context.Categories.OrderBy(c => c.Name).ToListAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetCategory(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var category = await context.Categories.FindAsync(id);

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var existingCategory = await context.Categories.FindAsync(id);

        if (existingCategory == null)
            return NotFound();

        existingCategory.Name = category.Name;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var category = await context.Categories.FindAsync(id);

        if (category == null)
            return NotFound();

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
