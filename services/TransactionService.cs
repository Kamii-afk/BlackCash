using BlackCash.enums;
using BlackCash.models;

namespace BlackCash.services;

public class TransactionService {

    private int nextId = 1;
    private readonly List<Transaction> transactions = new List<Transaction>();

    public void AddTransaction(TransactionType transactionType, string description, decimal amount, DateTime date, Category category)
    {
        switch(transactionType)
        {
            case TransactionType.In:
                {
                TransactionIn t = new TransactionIn(nextId, description, amount, date, category);
                transactions.Add(t);
                nextId++;
                }
            break;
            
            case TransactionType.Out:
                {
                TransactionOut t = new TransactionOut(nextId , description, amount, date, category);
                transactions.Add(t);
                nextId++;
                }
            break;

            default:
                throw new ArgumentOutOfRangeException(nameof(transactionType));
        }
    }

    public IReadOnlyList<Transaction> GetAllTransactions()
    {
        return transactions.AsReadOnly();
    }

    //Não é responsabilidade de Services (deve alterar)
    public void ShowAllTransactions()
    {
        foreach(Transaction t in transactions)
        {
            t.ShowDetails();
        }
    }

    public bool RemoveTransaction(int id)
    {
        Transaction? transaction = transactions.Find(t => t.Id == id);

        if(transaction == null)
        {
            return false;
        }

        return transactions.Remove(transaction);
    }

    //Refazer balança
    public decimal CalculateBalance()
    {
        decimal balance = 0;
        
        foreach(Transaction t in transactions)
        {
            balance += t.GetBalanceImpact();
        }

        return balance;
    }
}