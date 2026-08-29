using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Tests.Integration;

// WebApplicationFactory<Program> de ponta a ponta pra BarberSaaS.API, trocando o SQL Server
// real por SQLite em memória. Ambiente fica em "Testing" (não "Development") de propósito —
// pula o bloco de Swagger/DbSeeder do Program.cs, que assume uma migration já aplicada
// contra um SQL Server de verdade; aqui cada teste cria e popula o próprio schema.
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Mantém a conexão SQLite aberta pela vida inteira da factory — "DataSource=:memory:"
    // apaga o banco assim que a última conexão fecha.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.UseEnvironment("Testing");

        // Program.cs exige um Jwt:Secret configurado — appsettings.json de produção vem
        // vazio de propósito (segredo real só existe em appsettings.Development.json, que
        // não é carregado no ambiente "Testing").
        builder.UseSetting("Jwt:Secret", "chave-de-teste-com-pelo-menos-32-caracteres-para-os-testes");

        builder.ConfigureServices(services =>
        {
            // Não basta remover só o DbContextOptions<AppDbContext> — o Program.cs registra
            // o provider SqlServer via UseSqlServer, que também registra internamente
            // serviços próprios do EF (IDatabaseProvider etc.) fora desse descriptor. Sem
            // removê-los também, o container acaba com dois providers (SqlServer + Sqlite)
            // registrados ao mesmo tempo e o EF recusa a inicializar.
            var descritoresDoEf = services
                .Where(d => d.ServiceType.Namespace != null && d.ServiceType.Namespace.StartsWith("Microsoft.EntityFrameworkCore"))
                .ToList();
            foreach (var descriptor in descritoresDoEf)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            using var scope = services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
