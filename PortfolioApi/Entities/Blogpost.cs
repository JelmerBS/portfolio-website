namespace PortfolioApi.Entities;

// EF Core-entiteit: één rij in de tabel "Blogposts" in SQL Server.
public class Blogpost
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string Inhoud { get; set; } = string.Empty;
    public DateTime Publicatiedatum { get; set; }
}
