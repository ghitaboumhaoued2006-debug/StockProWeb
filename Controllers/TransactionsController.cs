using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProWeb.Data;
using StockProWeb.Models;

namespace StockProWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public TransactionsController(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var transactions = await context.Transactions
            .Include(t => t.Product)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
        return Ok(transactions);
    }

    [HttpPost]
    public async Task<ActionResult<Transaction>> CreateTransaction([FromBody] Transaction transaction)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        // Update product quantity
        var product = await context.Products.FindAsync(transaction.ProductId);
        if (product != null)
        {
            if (transaction.Type == TransactionType.In)
                product.Quantity += transaction.Quantity;
            else if (transaction.Type == TransactionType.Out)
                product.Quantity -= transaction.Quantity;
        }

        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTransactions), transaction);
    }
}
