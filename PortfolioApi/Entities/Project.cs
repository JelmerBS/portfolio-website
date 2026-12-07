namespace PortfolioApi.Entities;

// EF Core-entiteit: één rij in de tabel "Projects" in SQL Server.
// Deze klasse gaat NOOIT rechtstreeks de API in of uit; daarvoor gebruiken we DTO's.
public class Project
{
    public int Id { get; set; }                 // Primaire sleutel, SQL Server nummert automatisch
    public string Titel { get; set; } = string.Empty;
    public string Beschrijving { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string? GitHubUrl { get; set; }      // Mag leeg zijn (nog geen repo)
    public DateTime Datum { get; set; }
}
