using System.Net;
using System.Net.Http.Json;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Auth;
using Xunit;

namespace PortfolioApi.Tests;

public class AuthTests : ApiTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public AuthTests(CustomWebApplicationFactory factory) : base(factory) { }

    // ---------- Zelf toegevoegd na feedback ----------

    [Fact]
    public async Task Logout_ZonderLogin_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.PostAsync("/api/auth/logout", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_OnbekendEmail_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bestaatniet@test.local", password = Wachtwoord });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- Oorspronkelijke tests ----------

    [Fact]
    public async Task Register_GeldigeGegevens_Geeft201EnRolGast()
    {
        // Arrange
        var client = AnoniemeClient();
        var email = "nieuw@test.local";

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password = Wachtwoord });

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var info = await response.Content.ReadFromJsonAsync<UserInfoDto>();
        Assert.Equal(email, info!.Email);
        Assert.Equal(Roles.Gast, Assert.Single(info.Roles));
    }

    [Fact]
    public async Task Register_ZelfdeEmailTweeKeer_Geeft400()
    {
        // Arrange
        var client = AnoniemeClient();
        var gegevens = new { email = "dubbel@test.local", password = Wachtwoord };
        await client.PostAsJsonAsync("/api/auth/register", gegevens);

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", gegevens);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_ZwakWachtwoord_Geeft400()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { email = "zwak@test.local", password = "abc" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_JuisteGegevens_Geeft200EnCookieWerkt()
    {
        // Arrange
        var client = AnoniemeClient();
        var gegevens = new { email = "login@test.local", password = Wachtwoord };
        await client.PostAsJsonAsync("/api/auth/register", gegevens);

        // Act
        var login = await client.PostAsJsonAsync("/api/auth/login", gegevens);

        // Assert
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        // Bewijs dat de cookie werkt: /me is alleen bereikbaar als je bent ingelogd
        var me = await client.GetFromJsonAsync<UserInfoDto>("/api/auth/me");
        Assert.Equal("login@test.local", me!.Email);
        Assert.Contains(Roles.Gast, me.Roles);
    }

    [Fact]
    public async Task Login_FoutWachtwoord_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();
        await client.PostAsJsonAsync("/api/auth/register", new { email = "fout@test.local", password = Wachtwoord });

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "fout@test.local", password = "VerkeerdWachtwoord1!" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_ZonderLogin_Geeft401()
    {
        // Arrange
        var client = AnoniemeClient();

        // Act
        var response = await client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
