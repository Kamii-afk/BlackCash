using BlackCash.enums;

namespace BlackCash.models;

public class Transaction
{
    public int Id {get; private set;}
    public string Description {get; private set;}
    public decimal Amount {get; private set;}
    public DateTime Date {get; private set;}
    public TransactionType Type {get; private set;}
    public Category Category {get; private set;}

    public Transaction(int id, string description, decimal amount, DateTime date, TransactionType type, Category category)
    {
        if(!TransactionIsValid(amount))
        {
            throw new ArgumentException("Transação Inválida");
        }
        
        this.Id = id;
        this.Description = description;
        this.Amount = amount;
        this.Date = date;
        this.Type = type;
        this.Category = category;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"\n ===== Transaction {Id} =====");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Amount: {Amount}");
        Console.WriteLine($"Date: {Date}");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Category: {Category.Name}");
        //Category ID and Transaction type may return the type, not the ID
    }

    public bool TransactionIsValid(decimal a)
    {
        if(a < 0)
        {
            return false;
        }else if(a == 0)
        {
            return false;
        }

        return true;
    }
}