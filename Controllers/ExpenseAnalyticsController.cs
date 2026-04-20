using ExpenseTracker.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("expenses")]
public class ExpenseAnalyticsController(IExpenseRepository repository) : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult GetSummary()
    {
        var summary = repository.GetSummaryByCategory();
        return Ok(new { total = summary.Values.Sum(), byCategory = summary });
    }

    [HttpGet("category/{category}")]
    public IActionResult GetByCategory(string category) =>
        Ok(repository.GetByCategory(category));

    [HttpGet("range")]
    public IActionResult GetByDateRange([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        if (from > to)
            return BadRequest(new { error = "'from' must be before or equal to 'to'." });

        return Ok(repository.GetByDateRange(from, to));
    }
}
