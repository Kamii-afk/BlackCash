using BlackCash.enums;
using BlackCash.models;

namespace BlackCash.interfaces;

public interface ITransactionService
{
    public void AddTransaction(TransactionType type, string description, decimal amount, DateTime date, Category category);
    public IReadOnlyList<Transaction> GetAllTransactions();
    public bool RemoveTransaction(int id);
    public bool HasTransactionsByCategory(int categoryId);
    public bool UpdateTransaction(int id, string description, decimal amount, DateTime date, Category category);
}