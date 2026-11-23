using BlackCash.Api.dtos;
using BlackCash.Core.enums;
using BlackCash.Core.interfaces;
using BlackCash.Core.models;
using BlackCash.Core.services;

var builder = WebApplication.CreateBuilder(args);

//Test Service for API Requests
builder.Services.AddOpenApi();
builder.Services.AddSingleton<TransactionService>();
builder.Services.AddSingleton<ITransactionService>(
    sp=> sp.GetRequiredService<TransactionService>()
);
builder.Services.AddSingleton<CategoryService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    var ts = app.Services.GetRequiredService<TransactionService>();
    var cs = app.Services.GetRequiredService<CategoryService>();

    cs.AddCategory("Salario", "Renda Mensal");
    cs.AddCategory("Alimentação", "Gastos com comida");
    cs.AddCategory("Lazer", "Entretenimento");

    var salary = cs.GetCategoryById(1)!;
    var food = cs.GetCategoryById(2)!;
    var leisure = cs.GetCategoryById(3)!;

    ts.AddTransaction(TransactionType.In, "Salario", 1200, DateTime.Now, salary);
    ts.AddTransaction(TransactionType.Out, "Hamburguer", 20, DateTime.Now, food);
    ts.AddTransaction(TransactionType.Out, "Filme", 20, DateTime.Now, leisure);
}

app.UseHttpsRedirection();

app.UseCors("ReactPolicy");

app.MapGet("/api/wallet", (ITransactionService ts) =>
{
    var balance = ts.CalculateBalance();

    return Results.Ok(new
    {
        Balance = balance,
        Currency = "BRL"
    });
});

app.MapGet("/api/transactions", (ITransactionService ts) =>
{
    var transactions = ts.GetAllTransactions();

    var response = transactions.Select(t=> new TransactionResponse(
        t.Id,
        t.Description,
        t.Amount,
        t.Date,
        t is TransactionIn ? "In" : "Out"
    ));

    return Results.Ok(response);
});

app.Run();