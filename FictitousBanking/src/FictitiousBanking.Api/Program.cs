
using FictitousBanking.Application.Accounts;
using FictitousBanking.Domain.Accounts;
using FictitousBanking.Domain.Iban;
using FictitousBanking.Infrastructure.Accounts;
using FictitousBanking.Infrastructure.Iban;

namespace FictitiousBanking.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddSingleton<IAccountRepository, AccountRepository>();
        builder.Services.AddScoped<IIbanServie, IbanService>();
        builder.Services.AddScoped<IAccountService, AccountService>();


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi(); 
            app.UseSwagger(); // Serves the Swagger JSON
            app.UseSwaggerUI(); // Serves Swagger UI
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
