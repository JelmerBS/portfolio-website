using System.Net;
using System.Net.Http.Json;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Blogposts;
using Xunit;

namespace PortfolioApi.Tests;

public class BlogpostsTests : ApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public BlogpostsTests(CustomWebApplicationFactory factory) : base(factory) { }

    // ---------- Zelf toegevoegd na feedback ----------

    [Fact]
    public async Task Delete_OnbekendId_Geeft404()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);

        // Act
        var response = await editor.DeleteAsync("/api/blogposts/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403EnWijzigtNiets()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Blijft staan");
        var gast = await IngelogdeClientAsync();   // geen extra rol = Gast
        var wijziging = new UpdateBlogpostDto
        {
            Titel = "Gehackt", Inhoud = "X", Publicatiedatum = new DateTime(2026, 1, 1)
        };

        // Act
        var response = await gast.PutAsJsonAsync($"/api/blogposts/{bestaand.Id}", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        // Effect controleren: de blogpost is NIET aangepast
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<BlogpostDto>($"/api/blogposts/{bestaand.Id}");
        Assert.Equal("Blijft staan", opgehaald!.Titel);
    }

    // ---------- Oorspronkelijke tests ----------

    [Fact]
    public async Task GetAll_ZonderLogin_Geeft200EnBevatBlogpost()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Publieke blog");
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync("/api/blogposts");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var blogs = await response.Content.ReadFromJsonAsync<List<BlogpostDto>>();
        Assert.Contains(blogs!, b => b.Id == bestaand.Id && b.Titel == "Publieke blog");
    }

    [Fact]
    public async Task GetById_BestaandId_Geeft200EnJuisteGegevens()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Mijn eerste backend");
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync($"/api/blogposts/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var blog = await response.Content.ReadFromJsonAsync<BlogpostDto>();
        Assert.Equal("Mijn eerste backend", blog!.Titel);
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync("/api/blogposts/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderLogin_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/blogposts", NieuweBlogpost());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403()
    {
        // Arrange
        var gast = await IngelogdeClientAsync();

        // Act
        var response = await gast.PostAsJsonAsync("/api/blogposts", NieuweBlogpost());

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsAdmin_Geeft201EnBlogpostIsOpgeslagen()
    {
        // Arrange
        var admin = await IngelogdeClientAsync(Roles.Admin);

        // Act
        var response = await admin.PostAsJsonAsync("/api/blogposts", NieuweBlogpost("Door Admin"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var aangemaakt = await response.Content.ReadFromJsonAsync<BlogpostDto>();
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<BlogpostDto>($"/api/blogposts/{aangemaakt!.Id}");
        Assert.Equal("Door Admin", opgehaald!.Titel);
    }

    [Fact]
    public async Task Post_ZonderPublicatiedatum_Geeft400()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var ongeldig = NieuweBlogpost();
        ongeldig.Publicatiedatum = null;

        // Act
        var response = await editor.PostAsJsonAsync("/api/blogposts", ongeldig);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_AlsEditor_Geeft204EnWijzigtBlogpost()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Oude blogtitel");
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var wijziging = new UpdateBlogpostDto
        {
            Titel = "Nieuwe blogtitel", Inhoud = "Aangepaste inhoud", Publicatiedatum = new DateTime(2026, 11, 23)
        };

        // Act
        var response = await editor.PutAsJsonAsync($"/api/blogposts/{bestaand.Id}", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var opgehaald = await AnoniemeClient().GetFromJsonAsync<BlogpostDto>($"/api/blogposts/{bestaand.Id}");
        Assert.Equal("Nieuwe blogtitel", opgehaald!.Titel);
        Assert.Equal("Aangepaste inhoud", opgehaald.Inhoud);
    }

    [Fact]
    public async Task Put_OnbekendId_Geeft404()
    {
        // Arrange
        var editor = await IngelogdeClientAsync(Roles.Editor);
        var wijziging = new UpdateBlogpostDto
        {
            Titel = "X", Inhoud = "X", Publicatiedatum = new DateTime(2026, 11, 23)
        };

        // Act
        var response = await editor.PutAsJsonAsync("/api/blogposts/999999", wijziging);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsEditor_Geeft204EnBlogpostIsWeg()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Wordt verwijderd");
        var editor = await IngelogdeClientAsync(Roles.Editor);

        // Act
        var response = await editor.DeleteAsync($"/api/blogposts/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var daarna = await AnoniemeClient().GetAsync($"/api/blogposts/{bestaand.Id}");
        Assert.Equal(HttpStatusCode.NotFound, daarna.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403EnBlogpostBestaatNog()
    {
        // Arrange
        var bestaand = await MaakBlogpostAsync("Blijft bestaan");
        var gast = await IngelogdeClientAsync();

        // Act
        var response = await gast.DeleteAsync($"/api/blogposts/{bestaand.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var daarna = await AnoniemeClient().GetAsync($"/api/blogposts/{bestaand.Id}");
        Assert.Equal(HttpStatusCode.OK, daarna.StatusCode);
    }
}
