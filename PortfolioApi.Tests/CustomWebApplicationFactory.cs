using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PortfolioApi.Data;

namespace PortfolioApi.Tests;

// Start de ECHTE PortfolioApi in het geheugen, maar met een eigen testdatabase.
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // SQLite-database die alleen in het geheugen bestaat, zolang deze verbinding open is
    private readonly SqliteConnection _connection;

    public CustomWebApplicationFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // Tabellen (Projects, Blogposts en de Identity-tabellen) aanmaken in de testdatabase
        var options = new DbContextOptionsBuilder<PortfolioDbContext>().UseSqlite(_connection).Options;
        using var context = new PortfolioDbContext(options);
        context.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Andere omgeving: geen Swagger en geen user-secrets (dus geen echte Editor/Admin)
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // De SQL Server-registratie uit Program.cs weghalen...
            services.RemoveAll<DbContextOptions<PortfolioDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<PortfolioDbContext>>();

            // ...en vervangen door de SQLite-testdatabase
            services.AddDbContext<PortfolioDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();   // testdatabase verdwijnt
    }
}
