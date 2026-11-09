using System;
using System.Collections.Generic;

using BlackCash.models;
using BlackCash.services;
using BlackCash.enums;

public class Program
{
    public static void Main(string[] args)
    {
        TransactionService ts = new();
        CategoryService cs = new();

        cs.AddCategory("Alimentação", "Despesas relacionadas a alimentação basica");

        ts.AddTransaction(TransactionType.In, "Teste", 20, DateTime.Now, cs.GetCategoryById(1)!);
        ts.AddTransaction(TransactionType.In, "Teste", 50, DateTime.Now, cs.GetCategoryById(1)!);
        ts.AddTransaction(TransactionType.Out, "Teste saida", 30, DateTime.Now, cs.GetCategoryById(1)!);
        ts.AddTransaction(TransactionType.In, "Teste entrada", 40, DateTime.Now, cs.GetCategoryById(1)!);

        ts.RemoveTransaction(2);

        ts.ShowAllTransactions();
        Console.WriteLine($"{ts.CalculateBalance()}");
    }
}