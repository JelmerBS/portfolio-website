using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Blogposts;
using PortfolioApi.Dtos.Projects;

namespace PortfolioApi.Tests;

// Gedeelde hulpmethodes, zodat de tests zelf kort en leesbaar blijven.
public abstract class ApiTestBase
{
    protected const string Wachtwoord = "Test123!";
    protected readonly CustomWebApplicationFactory Factory;

    protected ApiTestBase(CustomWebApplicationFactory factory)
    {
        Factory = factory;
    }

    // Een client ZONDER login
    protected HttpClient AnoniemeClient() => Factory.CreateClient();

    // Registreert een nieuwe gebruiker via de ECHTE register-route (rol Gast),
    // geeft hem eventueel een extra rol, en logt in via de ECHTE login-route.
    // De client bewaart de cookie en stuurt hem automatisch mee.
    protected async Task<HttpClient> IngelogdeClientAsync(string? extraRol = null)
    {
        var client = Factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@test.local";   // uniek e-mailadres per test

        var register = await client.PostAsJsonAsync("/api/auth/register", new { email, password = Wachtwoord });
        register.EnsureSuccessStatusCode();

        if (extraRol is not null)
        {
            // Net als jouw lokale script: rol rechtstreeks via de UserManager toekennen
            using var scope = Factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var user = await userManager.FindByEmailAsync(email);
            await userManager.AddToRoleAsync(user!, extraRol);
        }

        // Inloggen NA de rolwijziging, zodat de rol in de cookie staat
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Wachtwoord });
        login.EnsureSuccessStatusCode();

        // CSRF-token ophalen (opdracht 6) en voortaan bij elk verzoek meesturen,
        // net zoals de React-app dat doet bij schrijfacties.
        var csrf = await client.GetFromJsonAsync<CsrfAntwoord>("/api/security/csrf");
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", csrf!.Token);

        return client;
    }

    protected static CreateProjectDto NieuwProject(string titel = "Testproject") => new()
    {
        Titel = titel,
        Beschrijving = "Beschrijving voor de test",
        Categorie = "C#",
        Datum = new DateTime(2025, 6, 1)
    };

    protected static CreateBlogpostDto NieuweBlogpost(string titel = "Testblog") => new()
    {
        Titel = titel,
        Inhoud = "Inhoud voor de test",
        Publicatiedatum = new DateTime(2026, 11, 22)
    };

    // Maakt een project aan als Editor en geeft het resultaat terug (handig voor Arrange)
    protected async Task<ProjectDto> MaakProjectAsync(string titel = "Testproject")
    {
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var response = await editor.PostAsJsonAsync("/api/projects", NieuwProject(titel));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProjectDto>())!;
    }

    protected async Task<BlogpostDto> MaakBlogpostAsync(string titel = "Testblog")
    {
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var response = await editor.PostAsJsonAsync("/api/blogposts", NieuweBlogpost(titel));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<BlogpostDto>())!;
    }

    private record CsrfAntwoord(string Token);
}
