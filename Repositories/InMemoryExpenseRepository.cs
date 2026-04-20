using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories;

public class InMemoryExpenseRepository : IExpenseRepository
{
    private readonly List<Expense> _expenses = [];

    public IEnumerable<Expense> GetAll() => _expenses.OrderByDescending(e => e.Date).ToList();

    public Expense? GetById(Guid id) => _expenses.FirstOrDefault(e => e.Id == id);

    public Expense Add(Expense expense)
    {
        _expenses.Add(expense);
        return expense;
    }

    public Expense? Update(Guid id, UpdateExpenseRequest request)
    {
        var expense = _expenses.FirstOrDefault(e => e.Id == id);
        if (expense is null) return null;

        if (request.Name is not null) expense.Name = request.Name;
        if (request.Amount is not null) expense.Amount = request.Amount.Value;
        if (request.Date is not null) expense.Date = request.Date.Value;
        if (request.Category is not null) expense.Category = request.Category;
        if (request.Notes is not null) expense.Notes = request.Notes;
        expense.UpdatedAt = DateTime.UtcNow;

        return expense;
    }

    public bool Delete(Guid id)
    {
        var expense = _expenses.FirstOrDefault(e => e.Id == id);
        if (expense is null) return false;
        _expenses.Remove(expense);
        return true;
    }

    public IEnumerable<Expense> GetByCategory(string category) =>
        _expenses
            .Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(e => e.Date)
            .ToList();

    public IEnumerable<Expense> GetByDateRange(DateOnly from, DateOnly to) =>
        _expenses
            .Where(e => e.Date >= from && e.Date <= to)
            .OrderByDescending(e => e.Date)
            .ToList();

    public Dictionary<string, decimal> GetSummaryByCategory() =>
        _expenses
            .GroupBy(e => e.Category)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
}
