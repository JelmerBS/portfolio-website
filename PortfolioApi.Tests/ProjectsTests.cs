using System.Net;
using System.Net.Http.Json;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Projects;
using Xunit;

namespace PortfolioApi.Tests;

public class ProjectsTests : ApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public ProjectsTests(CustomWebApplicationFactory factory) : base(factory) { }

    // ---------- Zelf toegevoegd na feedback ----------

    [Fact]
    public async Task Put_ZonderLogin_Geeft401()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Origineel");
        var client = AnoniemeClient();
        var wijziging = new UpdateProjectDto
        {
            Titel = "Nieuw", Beschrijving = "X", Categorie = "C#", Datum = new DateTime(2026, 1, 1)
        };

        // Act
        var response = await client.PutAsJsonAsync($"/api/projects/{bestaand.Id}", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- Oorspronkelijke tests ----------

    // ---------- GET (publiek) ----------

    [Fact]
    public async Task GetAll_ZonderLogin_Geeft200EnBevatProject()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Zichtbaar voor iedereen");
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var projecten = await response.Content.ReadFromJsonAsync<List<ProjectDto>>();
        Assert.Contains(projecten!, p => p.Id == bestaand.Id && p.Titel == "Zichtbaar voor iedereen");
    }

    [Fact]
    public async Task GetById_BestaandId_Geeft200EnJuisteGegevens()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Marine Guardian");
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync($"/api/projects/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var project = await response.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.Equal("Marine Guardian", project!.Titel);
        Assert.Equal("C#", project.Categorie);
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync("/api/projects/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- POST ----------

    [Fact]
    public async Task Post_ZonderLogin_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403EnSlaatNietsOp()
    {
        // Arrange
        var gast = await IngelogdeClientAsync();   // alleen rol Gast
        var voor = await AnoniemeClient().GetFromJsonAsync<List<ProjectDto>>("/api/projects");

        // Act
        var response = await gast.PostAsJsonAsync("/api/projects", NieuwProject("Mag niet"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var na = await AnoniemeClient().GetFromJsonAsync<List<ProjectDto>>("/api/projects");
        Assert.Equal(voor!.Count, na!.Count);   // er is niets bijgekomen
    }

    [Fact]
    public async Task Post_AlsEditor_Geeft201EnProjectIsOpgeslagen()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);

        // Act
        var response = await editor.PostAsJsonAsync("/api/projects", NieuwProject("Door Editor"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var aangemaakt = await response.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.True(aangemaakt!.Id > 0);   // de database heeft een Id gekozen
        // Effect controleren: het project is echt opgeslagen
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<ProjectDto>($"/api/projects/{aangemaakt.Id}");
        Assert.Equal("Door Editor", opgehaald!.Titel);
    }

    [Fact]
    public async Task Post_AlsAdmin_Geeft201()
    {
        // Arrange
        var admin = await IngelogdeClientAsync(Roles.Admin);

        // Act
        var response = await admin.PostAsJsonAsync("/api/projects", NieuwProject("Door Admin"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderTitel_Geeft400()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var ongeldig = NieuwProject();
        ongeldig.Titel = "";

        // Act
        var response = await editor.PostAsJsonAsync("/api/projects", ongeldig);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderDatum_Geeft400()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var ongeldig = NieuwProject();
        ongeldig.Datum = null;

        // Act
        var response = await editor.PostAsJsonAsync("/api/projects", ongeldig);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- PUT ----------

    [Fact]
    public async Task Put_AlsEditor_Geeft204EnWijzigtProject()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Oude titel");
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var wijziging = new UpdateProjectDto
        {
            Titel = "Nieuwe titel", Beschrijving = "Aangepast", Categorie = "Java",
            Datum = new DateTime(2026, 1, 1)
        };

        // Act
        var response = await editor.PutAsJsonAsync($"/api/projects/{bestaand.Id}", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<ProjectDto>($"/api/projects/{bestaand.Id}");
        Assert.Equal("Nieuwe titel", opgehaald!.Titel);
        Assert.Equal("Java", opgehaald.Categorie);
    }

    [Fact]
    public async Task Put_OnbekendId_Geeft404()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var wijziging = new UpdateProjectDto
        {
            Titel = "X", Beschrijving = "X", Categorie = "C#", Datum = new DateTime(2026, 1, 1)
        };

        // Act
        var response = await editor.PutAsJsonAsync("/api/projects/999999", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403EnWijzigtNiets()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Blijft hetzelfde");
        var gast = await IngelogdeClientAsync();
        var wijziging = new UpdateProjectDto
        {
            Titel = "Gehackt", Beschrijving = "X", Categorie = "C#", Datum = new DateTime(2026, 1, 1)
        };

        // Act
        var response = await gast.PutAsJsonAsync($"/api/projects/{bestaand.Id}", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<ProjectDto>($"/api/projects/{bestaand.Id}");
        Assert.Equal("Blijft hetzelfde", opgehaald!.Titel);
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task Delete_AlsAdmin_Geeft204EnProjectIsWeg()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Wordt verwijderd");
        var admin = await IngelogdeClientAsync(Roles.Admin);

        // Act
        var response = await admin.DeleteAsync($"/api/projects/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var daarna = await AnoniemeClient().GetAsync($"/api/projects/{bestaand.Id}");
        Assert.Equal(HttpStatusCode.NotFound, daarna.StatusCode);   // effect: echt weg
    }

    [Fact]
    public async Task Delete_OnbekendId_Geeft404()
    {
        // Arrange
        var admin = await IngelogdeClientAsync(Roles.Admin);

        // Act
        var response = await admin.DeleteAsync("/api/projects/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ZonderLogin_Geeft401EnProjectBestaatNog()
    {
        // Arrange
        var bestaand = await MaakProjectAsync("Blijft bestaan");
        var client = AnoniemeClient();

        // Act
        var response = await client.DeleteAsync($"/api/projects/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var daarna = await client.GetAsync($"/api/projects/{bestaand.Id}");
        Assert.Equal(HttpStatusCode.OK, daarna.StatusCode);
    }

    // ---------- CSRF-bescherming (opdracht 6) ----------

    [Fact]
    public async Task Post_AlsEditorZonderCsrfToken_Geeft400EnSlaatNietsOp()
    {
        // Arrange: ingelogde Editor, maar we halen het CSRF-token weg
        var editor = await IngelogdeClientAsync(Roles.Editor);
        editor.DefaultRequestHeaders.Remove("X-CSRF-TOKEN");
        var voor = await AnoniemeClient().GetFromJsonAsync<List<ProjectDto>>("/api/projects");

        // Act
        var response = await editor.PostAsJsonAsync("/api/projects", NieuwProject("Zonder token"));

        // Assert: de API weigert het verzoek en er is niets bijgekomen
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var na = await AnoniemeClient().GetFromJsonAsync<List<ProjectDto>>("/api/projects");
        Assert.Equal(voor!.Count, na!.Count);
    }
}
