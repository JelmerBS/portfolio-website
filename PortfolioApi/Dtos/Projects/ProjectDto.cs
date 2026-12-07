namespace PortfolioApi.Dtos.Projects;

// Uitvoer-DTO: dit is wat GET (en POST als antwoord) als JSON teruggeeft.
public record ProjectDto(
    int Id,
    string Titel,
    string Beschrijving,
    string Categorie,
    string? GitHubUrl,
    DateTime Datum);
