# PortfolioApi – backend voor mijn portfoliosite (opdracht 3 WPFW)

Jelmer van den Bos – 25152211 – H-2-SE.4

Een ASP.NET Core Web API die CRUD aanbiedt voor **projecten** en **blogposts**.
Gegevens worden via Entity Framework Core opgeslagen in SQL Server.

## Techniek

| Onderdeel       | Keuze                                                          |
|-----------------|----------------------------------------------------------------|
| .NET-versie     | .NET 10 (`net10.0`)                                            |
| API-stijl       | **Controllers** (`[ApiController]`)                            |
| Codestructuur   | **Lagen**: Controllers → Services → Data (EF Core) → SQL Server |
| Database        | SQL Server Express (`localhost\SQLEXPRESS`)                    |
| ORM             | Entity Framework Core 10 met eigen `PortfolioDbContext`        |
| Database maken  | **EF Core-migratie** (`InitialCreate`)                          |
| Testen          | Swagger UI (Swashbuckle.AspNetCore)                            |

## Mappenstructuur

```
PortfolioApi/
├── Controllers/        HTTP-laag: routes en statuscodes
│   ├── ProjectsController.cs
│   └── BlogpostsController.cs
├── Services/           Applicatielogica + omzetting entiteit <-> DTO
│   ├── IProjectService.cs / ProjectService.cs
│   └── IBlogpostService.cs / BlogpostService.cs
├── Data/               Datatoegang
│   └── PortfolioDbContext.cs
├── Entities/           EF Core-entiteiten (tabellen)
│   ├── Project.cs
│   └── Blogpost.cs
├── Dtos/               Wat de API ontvangt en terugstuurt
│   ├── Projects/       ProjectDto, CreateProjectDto, UpdateProjectDto
│   └── Blogposts/      BlogpostDto, CreateBlogpostDto, UpdateBlogpostDto
├── Migrations/         Door EF Core gegenereerde migraties
├── appsettings.json    Bevat de connectionstring "PortfolioDb"
└── Program.cs          Registratie van services (DI) en de middleware-pipeline
```

## Endpoints

| Methode | Route                  | Resultaat                  |
|---------|------------------------|----------------------------|
| GET     | `/api/projects`        | 200 + lijst                |
| GET     | `/api/projects/{id}`   | 200, of 404 als onbekend   |
| POST    | `/api/projects`        | 201 Created                |
| PUT     | `/api/projects/{id}`   | 204, of 404 als onbekend   |
| DELETE  | `/api/projects/{id}`   | 204, of 404 als onbekend   |
| GET     | `/api/blogposts`       | 200 + lijst                |
| GET     | `/api/blogposts/{id}`  | 200, of 404 als onbekend   |
| POST    | `/api/blogposts`       | 201 Created                |
| PUT     | `/api/blogposts/{id}`  | 204, of 404 als onbekend   |
| DELETE  | `/api/blogposts/{id}`  | 204, of 404 als onbekend   |

## SQL Server configureren

De connectionstring staat in `appsettings.json`:

```json
"ConnectionStrings": {
  "PortfolioDb": "Server=localhost\\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

- `Server=localhost\SQLEXPRESS` – de lokale SQL Server Express-instantie.
- `Trusted_Connection=True` – inloggen met je Windows-account, dus er staat geen wachtwoord in de code.
- Gebruik je een andere instantie (bijv. `(localdb)\MSSQLLocalDB`), pas dan alleen `Server=` aan.

## Database aanmaken (migratie)

Eenmalig de EF Core-tool installeren:

```
dotnet tool install --global dotnet-ef
```

Daarna in de map `PortfolioApi`:

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

`migrations add` maakt de map `Migrations/` met C#-code die de tabellen `Projects` en `Blogposts` beschrijft.
`database update` voert die migratie uit op SQL Server en maakt database `PortfolioDb` aan.

## Starten

```
dotnet run
```

Open daarna **http://localhost:5080/swagger** voor Swagger UI.

## Identity, rollen en autorisatie (opdracht 4)

- Registreren: `POST /api/auth/register` → een nieuwe gebruiker krijgt altijd de rol **Gast**. Via registratie kun je nooit Editor of Admin worden.
- Inloggen: `POST /api/auth/login` → de API geeft een **authenticatiecookie** terug. Swagger en de browser sturen die automatisch mee.
- Uitloggen: `POST /api/auth/logout`. Wie ben ik: `GET /api/auth/me`.
- Rollen: **Gast**, **Editor**, **Admin** (policy `KanBewerken` = Editor of Admin).
- Alle GET-routes zijn publiek. POST, PUT en DELETE vereisen Editor of Admin: zonder login **401**, als Gast **403**.
- Na een rolwijziging moet de gebruiker **opnieuw inloggen**, omdat de rollen bij het inloggen in de cookie worden gezet.

### Identity-migratie toepassen
```
cd PortfolioApi
dotnet ef database update
```
Dit maakt naast `Projects` en `Blogposts` ook de Identity-tabellen aan (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, ...).

### Lokaal een Editor en Admin beschikbaar maken
Wachtwoorden staan **niet** in de repository, maar in user-secrets (buiten de projectmap):
```
cd PortfolioApi
dotnet user-secrets set "SeedUsers:Editor:Email" "editor@portfolio.local"
dotnet user-secrets set "SeedUsers:Editor:Password" "<eigen wachtwoord>"
dotnet user-secrets set "SeedUsers:Admin:Email" "admin@portfolio.local"
dotnet user-secrets set "SeedUsers:Admin:Password" "<eigen wachtwoord>"
dotnet run
```
Bij het opstarten maakt `Data/IdentitySeeder.cs` de rollen aan en koppelt deze gebruikers aan Editor en Admin.
Een gewone gebruiker (Gast) maak je via `POST /api/auth/register`.
Wachtwoordeisen: minimaal 6 tekens, met hoofdletter, kleine letter, cijfer en leesteken.

## Tests (xUnit)

Het testproject `PortfolioApi.Tests` staat in dezelfde solution (`PortfolioApi.slnx`). Vanuit de map met de solution:
```
dotnet test
```
De tests starten de echte API in het geheugen (`WebApplicationFactory`) en sturen echte HTTP-verzoeken.
Ze gebruiken een eigen **SQLite-database in het geheugen**; de SQL Server-database wordt niet aangeraakt.
