using System;
using System.Collections.Generic;

using BlackCash.models;
using BlackCash.enums;
using BlackCash.services;

public class Program
{
    public static void Main(string[] args)
    {
        TransactionService ts = new TransactionService();

        Category c1 = new Category(1, "Foods", "teste");

        ts.AddTransaction("Teste", 20, DateTime.Now, TransactionType.Income, c1);
        ts.AddTransaction("Teste", 50, DateTime.Now, TransactionType.Income, c1);
        ts.AddTransaction("Teste saida", 30, DateTime.Now, TransactionType.Expense, c1);
        ts.AddTransaction("Teste entrada", 40, DateTime.Now, TransactionType.Income, c1);

        ts.RemoveTransaction(2);

        ts.ShowAllTransactions();
        Console.WriteLine($"{ts.CalculateBalance()}");
    }
}