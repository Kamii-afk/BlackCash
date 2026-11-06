using System;
using System.Collections.Generic;

using BlackCash.models;
using BlackCash.enums;

namespace BlackCash.services;

public class TransactionService {

    private int nextId = 1;
    private readonly List<Transaction> transactions = new List<Transaction>();

    public void AddTransaction(string description, decimal amount, DateTime date, TransactionType type, Category category)
    {
        Transaction t = new Transaction(nextId, description, amount, date, type, category);
        transactions.Add(t);
        nextId++;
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

    public decimal CalculateBalance()
    {
        decimal balance = 0;
        
        foreach(Transaction t in transactions)
        {
            if(t.Type == TransactionType.Income)
            {
                balance += t.Amount;
            }else if(t.Type == TransactionType.Expense)
            {
                balance -= t.Amount;
            }
        }

        return balance;
    }
}