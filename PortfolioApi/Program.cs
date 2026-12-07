using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Auth;
using PortfolioApi.Data;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services registreren (dependency injection) ----------

// Controllers aanzetten (Projects, Blogposts, Auth en Security).
// AutoValidateAntiforgeryToken: bij elke POST/PUT/DELETE moet een geldig CSRF-token meekomen (opdracht 6).
// AddControllersWithViews (i.p.v. AddControllers) is nodig omdat dit CSRF-filter in dat deel van ASP.NET zit.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Inlogcookie alleen via HTTPS (Secure). Alleen in de tests (omgeving "Testing", over http) zou dat niet werken.
// (Browsers accepteren Secure-cookies ook op http://localhost, dus lokaal ontwikkelen werkt gewoon.)
var secureCookies = builder.Environment.IsEnvironment("Testing")
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

// CSRF-bescherming: de frontend haalt een token op bij /api/security/csrf
// en stuurt het bij elke schrijfactie mee in de header X-CSRF-TOKEN.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "portfolio.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    // SameAsRequest: Secure zodra het verzoek via HTTPS binnenkwam. In Azure komt het verzoek via de HTTPS-ingress
    // van de API; met ASPNETCORE_FORWARDEDHEADERS_ENABLED=true herkent ASP.NET Core dat (zoals in MovieLab).
    // "Always" zou lokaal in Docker (http) een fout geven bij het maken van het token.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Swagger: genereert de API-beschrijving en de Swagger UI-pagina
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext registreren: EF Core praat via de SQL Server-provider met de database.
// De connectionstring staat in appsettings.json onder "ConnectionStrings:PortfolioDb".
builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PortfolioDb"),
        // Opnieuw proberen bij een tijdelijke fout, bijv. als de Azure-database nog aan het opstarten is.
        sql => sql.EnableRetryOnFailure()));

// Identity: gebruikers + rollen, opgeslagen via EF Core in PortfolioDbContext.
// Registreert o.a. UserManager, SignInManager, RoleManager en de authenticatiecookie.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>();

// Standaard stuurt de cookie je door naar een loginpagina (redirect).
// Een API heeft geen loginpagina, dus we geven netjes 401 en 403 terug.
builder.Services.ConfigureApplicationCookie(options =>
{
    // HttpOnly: JavaScript kan de inlogcookie niet uitlezen. Secure: alleen via HTTPS.
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = secureCookies;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized; // niet ingelogd
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;    // ingelogd, maar geen rechten
        return Task.CompletedTask;
    };
});

// Autorisatieregel: schrijven mag alleen met rol Editor OF Admin.
// Admin staat er expliciet in; Admin krijgt niet "vanzelf" de rechten van Editor.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.KanBewerken, policy => policy.RequireRole(Roles.Editor, Roles.Admin));

// Services registreren. Scoped = één object per HTTP-request,
// net als de DbContext die ze via hun constructor krijgen.
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogpostService, BlogpostService>();

var app = builder.Build();

// In Docker en Azure maakt de API zelf de tabellen aan met de EF Core-migraties.
// Aan te zetten met de instelling Database__MigrateOnStartup=true (staat in compose.yaml en in Azure).
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
    await db.Database.MigrateAsync();
}

// Rollen (en lokaal de Editor/Admin uit user-secrets) aanmaken bij het opstarten
await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

// ---------- Middleware-pipeline: de route die een request doorloopt ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Geen UseHttpsRedirection meer: in Azure zorgt de ingress voor HTTPS en praat nginx
// binnen de omgeving via http met de API. Een redirect zou die interne verzoeken breken.
app.UseAuthentication();   // 1. Wie ben je? (leest de cookie)
app.UseAuthorization();    // 2. Wat mag je? (controleert rol/policy)

// Koppelt de [Route]-attributen van de controllers aan URL's
app.MapControllers();

app.Run();

// Nodig zodat het testproject de app kan opstarten (WebApplicationFactory<Program>)
public partial class Program { }
