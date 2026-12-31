using System.Text.Json.Serialization;
using CashBox.Api.Middlewares;
using CashBox.Api.Services;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Commons.Interfaces.Services;
using CashBox.Repository;
using CashBox.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<CashBoxDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CashBox")));

builder.Services.AddScoped<IBankRepository, BankRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICreditCardRepository, CreditCardRepository>();
builder.Services.AddScoped<ICreditCardTransactionRepository, CreditCardTransactionRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IRecurringExpenseRepository, RecurringExpenseRepository>();

builder.Services.AddScoped<IBankService, BankService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICreditCardService, CreditCardService>();
builder.Services.AddScoped<ICreditCardTransactionService, CreditCardTransactionService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IRecurringExpenseService, RecurringExpenseService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Cria o banco, se não existir, e aplica as migrations pendentes.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<CashBoxDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
// Fica primeiro para tratar os erros de tudo que vem depois.
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Mostra no log o endereço e a porta, assim que a API estiver pronta para receber requisições.
app.Lifetime.ApplicationStarted.Register(() =>
    app.Logger.LogInformation("Meu Caixa rodando em {Urls}", string.Join(" e ", app.Urls)));

app.Run();
