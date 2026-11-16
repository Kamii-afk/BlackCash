using BlackCash.Core.enums;
using BlackCash.Core.models;
using BlackCash.Core.interfaces;

namespace BlackCash.Core.services;

public class TransactionService : ITransactionService {

    private int nextId = 1;
    private readonly List<Transaction> transactions = new List<Transaction>();
    public void AddTransaction(TransactionType transactionType, string description, decimal amount, DateTime date, Category category)
    {
        if(category == null || !category.Active)
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }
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

    public IReadOnlyList<Transaction> GetTransactionsByType<Type>() where Type : class
    {

        var TypeQuery = from T in transactions
                        where T is Type
                        select T;

        return TypeQuery.ToList();
    }

    public IReadOnlyList<Transaction> GetTransactionsByCategory(int categoryId)
    {
        var CategoryQuery = from t in transactions
                            where t.Category.Id == categoryId
                            select t;

        return CategoryQuery.ToList();
    }

    public IReadOnlyList<Transaction> GetTransactionsByPerior(DateTime periodInit, DateTime periodFinal)
    {
        var periodQuery = 
            from t in transactions
            where t.Date >= periodInit && t.Date <= periodFinal
            select t;

        return periodQuery.ToList();
    }

    public IReadOnlyList<Transaction> GetTransactionsOrderedByAmount(bool descending)
    {
        if(descending)
        {
            var queryByAmount = 
                from t in transactions
                orderby t.Amount descending
                select t;
            
            return queryByAmount.ToList();

        }else
        {
            var queryByAmount =
                from t in transactions
                orderby t.Amount
                select t;

            return queryByAmount.ToList();
        }
    }

    public decimal GetTransactionsByType(TransactionType type)
    {
        if(type == TransactionType.In)
        {
            return transactions
            .OfType<TransactionIn>()
            .Sum(t => t.Amount);
        }

        return transactions
        .OfType<TransactionOut>()
        .Sum(t => t.Amount);
    }

    public bool HasTransactionsByCategory(int categoryId)
    {
        if(transactions.Any(t => t.Category.Id == categoryId))
        {
            return true;
        }

        return false;
    }

    public bool UpdateTransaction(int id, string description, decimal amount, DateTime date, Category category)
    {
        var T = transactions.Find(t => t.Id == id);
        
        if(T == null)
        {
            throw new ArgumentException("Invalid Transaction");
        }
        if(category.Active == false)
        {
            throw new ArgumentException("Invalid Category");
        }

        T.UpdateTransaction(description, amount, date, category);
        return true;
    }


}