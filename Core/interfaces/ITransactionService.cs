using BlackCash.Core.enums;
using BlackCash.Core.models;

namespace BlackCash.Core.interfaces;

public interface ITransactionService
{
    public void AddTransaction(TransactionType type, string description, decimal amount, DateTime date, Category category);
    public IReadOnlyList<Transaction> GetAllTransactions();
    public bool RemoveTransaction(int id);
    decimal CalculateBalance();
    public bool HasTransactionsByCategory(int categoryId);
    public bool UpdateTransaction(int id, string description, decimal amount, DateTime date, Category category);
}