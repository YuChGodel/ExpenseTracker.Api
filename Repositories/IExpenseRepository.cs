using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories;

public interface IExpenseRepository
{
    IEnumerable<Expense> GetAll();
    Expense? GetById(Guid id);
    Expense Add(Expense expense);
    Expense? Update(Guid id, UpdateExpenseRequest request);
    bool Delete(Guid id);
    IEnumerable<Expense> GetByCategory(string category);
    IEnumerable<Expense> GetByDateRange(DateOnly from, DateOnly to);
    Dictionary<string, decimal> GetSummaryByCategory();
}
