namespace BlackCash.Core.models;

public abstract class Transaction
{
    public int Id {get; private set;}
    public string Description {get; private set;}
    public decimal Amount {get; private set;}
    public DateTime Date {get; private set;}
    public Category Category {get; private set;}

    public Transaction(int id, string description, decimal amount, DateTime date, Category category)
    {
        if(!TransactionIsValid(amount))
        {
            throw new ArgumentException("Transação Inválida");
        }
        
        this.Id = id;
        this.Description = description;
        this.Amount = amount;
        this.Date = date;
        this.Category = category;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"\n ===== Transaction {Id} =====");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Amount: {Amount}");
        Console.WriteLine($"Date: {Date}");
        Console.WriteLine($"Category: {Category.Name}");
        //Category ID and Transaction type may return the type, not the ID
    }

    public abstract decimal GetBalanceImpact();

    public abstract bool TransactionIsValid(decimal a);

    public void UpdateTransaction(string description, decimal amount, DateTime date, Category category)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Valor Inválido");
        }
        
        Description = description;
        Amount = amount;
        Date = date;
        Category = category;
    }
}

/* public class UpdateTransaction
{
    public string? Description {get; set;}
    public decimal? Amount {get; set;}
    public DateTime? Date {get; set;}
    public Category? Category {get; set;}
} */