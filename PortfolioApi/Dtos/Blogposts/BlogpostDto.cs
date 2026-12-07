namespace PortfolioApi.Dtos.Blogposts;

// Uitvoer-DTO: dit is wat GET (en POST als antwoord) als JSON teruggeeft.
public record BlogpostDto(
    int Id,
    string Titel,
    string Inhoud,
    DateTime Publicatiedatum);
