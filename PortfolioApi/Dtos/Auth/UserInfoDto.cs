namespace PortfolioApi.Dtos.Auth;

// Uitvoer van GET /api/auth/me: wie ben ik en welke rollen heb ik?
// Handig om te controleren of de cookie werkt, en later voor de React-frontend.
public record UserInfoDto(string Email, IList<string> Roles);
