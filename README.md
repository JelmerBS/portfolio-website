# Portfolio Jelmer van den Bos – React + ASP.NET Core + SQL Server

Docker, GitHub Actions en Azure volgen het lesvoorbeeld **MovieLab (les 11/12)**, aangepast voor SQL Server / Azure SQL Database.

Mijn portfolio-website (WPFW, opdrachten 3–6):

| Map | Wat |
|---|---|
| `PortfolioApi/` | ASP.NET Core Web API (controllers → services → EF Core), Identity, rollen. Details: [PortfolioApi/README.md](PortfolioApi/README.md) |
| `PortfolioApi.Tests/` | xUnit-integratietests via HTTP (WebApplicationFactory + SQLite in het geheugen) |
| `frontend/` | React-app (Vite, JavaScript, React Router) |
| `compose.yaml` | Frontend, API en database samen in containers |
| `.github/workflows/ci-cd.yml` | GitHub Actions: testen, bouwen en publiceren naar Azure |
| `docs/AZURE_STAPPEN.md` | Eenmalige inrichting van Azure |

---

## 1. Lokaal ontwikkelen (opdracht 5): `dotnet run` + `npm run dev`

**Nodig:** .NET 10 SDK, Node.js (LTS), SQL Server Express.

1. **Database en testrollen**: zie [PortfolioApi/README.md](PortfolioApi/README.md):
   - connectionstring in `PortfolioApi/appsettings.json` (`localhost\SQLEXPRESS`)
   - migraties toepassen: `cd PortfolioApi` → `dotnet ef database update`
   - Editor en Admin via user-secrets:
     ```
     cd PortfolioApi
     dotnet user-secrets set "SeedUsers:Editor:Email" "editor@portfolio.local"
     dotnet user-secrets set "SeedUsers:Editor:Password" "<wachtwoord>"
     dotnet user-secrets set "SeedUsers:Admin:Email" "admin@portfolio.local"
     dotnet user-secrets set "SeedUsers:Admin:Password" "<wachtwoord>"
     ```
     De seeder maakt ze aan bij het starten van de API. Een nieuw account via de website krijgt altijd de rol **Gast**.
2. **API starten** (terminal 1):
   ```
   cd PortfolioApi
   dotnet run
   ```
   API op `http://localhost:5080`, Swagger op `http://localhost:5080/swagger`.
3. **React starten** (terminal 2):
   ```
   cd frontend
   npm install        (alleen de eerste keer)
   npm run dev
   ```
   Website op `http://localhost:5173`.

### Hoe de lokale koppeling werkt
- React roept altijd `/api/...` aan (de functies in `frontend/src/api/`).
- De **Vite-proxy** (`frontend/vite.config.js`) stuurt `/api` door naar `http://localhost:5080`.
- Voor de browser komt alles van **één adres** (5173): geen CORS-instellingen nodig en de **Identity-cookie** wordt automatisch meegestuurd.
- Na het verversen vraagt React met `GET /api/auth/me` of je nog ingelogd bent en welke rol je hebt.
- Er staan **geen wachtwoorden of tokens** in de frontendcode of in `localStorage`; de login zit alleen in de HttpOnly-cookie.

### Cookies en CSRF (aandachtspunten voor deployment)
- **Secure**: de inlogcookie wordt alleen via HTTPS verstuurd (`CookieSecurePolicy.Always`; alleen in de tests via http uitgezonderd).
  De antiforgery-cookie is Secure zodra het verzoek via HTTPS binnenkomt (`SameAsRequest`). Online roept Nginx de API via
  de interne HTTPS-ingress aan; met `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` herkent de API dat HTTPS-schema (zoals in MovieLab).
- **Swagger**: schrijfacties via Swagger hebben nu ook een CSRF-token nodig; gebruik daarvoor de website.
- **HttpOnly**: JavaScript kan de cookies niet uitlezen.
- **SameSite**: Lax voor de inlogcookie, Strict voor de antiforgery-cookie.
- **CSRF**: cookies worden automatisch meegestuurd, dus een andere website zou namens jou een schrijfactie kunnen proberen.
  Daarom haalt de frontend vóór elke POST/PUT/DELETE een token op bij `GET /api/security/csrf` en stuurt het mee
  in de header `X-CSRF-TOKEN` (`frontend/src/api/client.js`). De API controleert dat token bij elke schrijfactie
  (`AutoValidateAntiforgeryToken` in `Program.cs`). Registreren en inloggen zijn uitgezonderd (nog geen sessie).
- Frontend en API staan ook online op **hetzelfde adres** (Nginx stuurt `/api` door), zodat de cookie gewoon werkt.

### Bewijs: build en tests
```
cd frontend
npm run build
cd ..
dotnet test
```

---

## 2. Lokaal met containers (opdracht 6): Docker Compose

**Nodig:** Docker Desktop.

1. Kopieer `.env.example` naar `.env` en vul eigen wachtwoorden in. `.env` staat in `.gitignore` en gaat nooit naar GitHub.
2. Starten (in de hoofdmap):
   ```
   docker compose up -d --build
   docker compose ps
   ```
   Website: **http://localhost:8080**

| Service | Wat | Hoe bereikbaar |
|---|---|---|
| `web` | Nginx met de React-productiebuild | browser → `localhost:8080`; stuurt `/api` door naar `http://api:8080` |
| `api` | ASP.NET Core-API | alleen binnen het Compose-netwerk; database via `db:1433` |
| `db` | SQL Server 2022 (bestaande image) | benoemd volume `portfolio-data`; vanaf je laptop op `localhost:14330` |

- **Migraties**: de API past bij het opstarten de EF Core-migraties toe (`Database__MigrateOnStartup=true`).
- **Testrollen**: de Editor en Admin uit `.env` worden door de seeder aangemaakt.
- **Gegevens blijven bewaard**: maak een project aan, vervang de containers en controleer dat het er nog is:
  ```
  docker compose up -d --force-recreate
  ```
  Het volume `portfolio-data` blijft bestaan. Alleen `docker compose down -v` verwijdert het (niet doen).
- Stoppen: `docker compose down`

---

## 3. Publiceren naar Azure (opdracht 6)

Eenmalige inrichting: zie **[docs/AZURE_STAPPEN.md](docs/AZURE_STAPPEN.md)** (registry, Azure SQL Database, Container Apps, toegang voor GitHub).

Daarna gaat elke nieuwe versie via **GitHub Actions** (`.github/workflows/ci-cd.yml`):

| Job | Wat | Wanneer |
|---|---|---|
| `verify` | `dotnet test` + `npm ci` / `npm run build` | bij elke push en pull request |
| `publish` | twee images bouwen en pushen naar Azure Container Registry (tag = commit) | na geslaagde verify, op `main`, als `ENABLE_AZURE_DEPLOYMENT=true` |
| `deploy` | tijdelijke firewallregel → EF Core-migratiebundle op Azure SQL → Container Apps bijwerken | na publish |

**Opnieuw publiceren:** commit en push naar `main` (of start de workflow handmatig via **Actions → Run workflow**).
De database blijft bestaan; alleen de containers worden vervangen. Opnieuw inloggen na een publicatie kan nodig zijn.

**Migraties:** lokaal in Docker past de API ze bij het opstarten toe (`Database__MigrateOnStartup=true`).
Op Azure doet de workflow dat met een EF Core-migratiebundle, net als in MovieLab.

**Geheimen** (connectionstring, wachtwoorden Editor/Admin) staan als *secrets* in Azure Container Apps
en als GitHub-environment-secret `DB_CONNECTION`, niet in de repository.
