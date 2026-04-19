using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProWeb.Data;
using StockProWeb.Models;

namespace StockProWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public ProductsController(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var products = await context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var product = await context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var existingProduct = await context.Products.FindAsync(id);

        if (existingProduct == null)
            return NotFound();

        existingProduct.Name = product.Name;
        existingProduct.CategoryId = product.CategoryId;
        existingProduct.Quantity = product.Quantity;
        existingProduct.Price = product.Price;
        existingProduct.ExpirationDate = product.ExpirationDate;
        existingProduct.Barcode = product.Barcode;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var product = await context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
