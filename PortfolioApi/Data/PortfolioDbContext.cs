using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Entities;

namespace PortfolioApi.Data;

// De DbContext is de brug tussen C# en SQL Server.
// Elke DbSet wordt (na een migratie) een tabel in de database.
// IdentityDbContext<IdentityUser> voegt de Identity-tabellen toe:
// AspNetUsers (gebruikers + gehashte wachtwoorden), AspNetRoles, AspNetUserRoles, ...
public class PortfolioDbContext : IdentityDbContext<IdentityUser>
{
    // De opties (provider + connectionstring) komen uit AddDbContext in Program.cs
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Blogpost> Blogposts => Set<Blogpost>();

    // Extra regels voor de tabellen (Fluent API): verplichte velden en maximale lengtes
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Eerst Identity zijn eigen tabellen laten configureren, anders krijg je een fout
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(project =>
        {
            project.Property(p => p.Titel).IsRequired().HasMaxLength(100);
            project.Property(p => p.Beschrijving).IsRequired().HasMaxLength(1000);
            project.Property(p => p.Categorie).IsRequired().HasMaxLength(50);
            project.Property(p => p.GitHubUrl).HasMaxLength(300);
        });

        modelBuilder.Entity<Blogpost>(blogpost =>
        {
            blogpost.Property(b => b.Titel).IsRequired().HasMaxLength(150);
            blogpost.Property(b => b.Inhoud).IsRequired();
        });
    }
}
