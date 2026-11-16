namespace BlackCash.Core.models;

public class TransactionOut : Transaction
{
    public TransactionOut(int id, string description, decimal amount, DateTime date, Category category) : base(id, description, amount, date, category) {}

    public override bool TransactionIsValid(decimal a)
    {
        if(a <= 0)
        {
            return false;
        }

        return true;
    }

    public override decimal GetBalanceImpact()
    {
        return -Amount;
    }
}