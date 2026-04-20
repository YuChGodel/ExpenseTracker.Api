using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Models;

public record CreateExpenseRequest(
    [Required, MinLength(1)] string Name,
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")] decimal Amount,
    DateOnly Date,
    string? Category,
    string? Notes
);
