using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("expenses")]
public class ExpensesController(IExpenseRepository repository) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetAll());

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var expense = repository.GetById(id);
        return expense is null ? NotFound() : Ok(expense);
    }

    [HttpPost]
    public IActionResult Create(CreateExpenseRequest request)
    {
        var expense = new Expense
        {
            Name = request.Name.Trim(),
            Amount = request.Amount,
            Date = request.Date,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Uncategorized" : request.Category.Trim(),
            Notes = request.Notes?.Trim()
        };

        var created = repository.Add(expense);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, UpdateExpenseRequest request)
    {
        var updated = repository.Update(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = repository.Delete(id);
        return deleted ? NoContent() : NotFound();
    }
}
