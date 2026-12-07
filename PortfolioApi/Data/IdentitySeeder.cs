using Microsoft.AspNetCore.Identity;
using PortfolioApi.Auth;

namespace PortfolioApi.Data;

// Wordt bij het opstarten aangeroepen (zie Program.cs).
// 1. Maakt de rollen Gast, Editor en Admin aan als ze nog niet bestaan.
// 2. Maakt LOKAAL een Editor- en Admin-gebruiker aan, maar alleen als je daarvoor
//    e-mail en wachtwoord in user-secrets hebt gezet. Er staan dus geen wachtwoorden in de code.
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        // Een "scope" maken, omdat RoleManager en UserManager Scoped services zijn
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        // 1. Rollen aanmaken
        foreach (var role in Roles.Alle)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Lokale testgebruikers (gegevens uit user-secrets: SeedUsers:Editor:Email, enz.)
        await EnsureUserInRoleAsync(userManager, config, "Editor", Roles.Editor);
        await EnsureUserInRoleAsync(userManager, config, "Admin", Roles.Admin);
    }

    private static async Task EnsureUserInRoleAsync(
        UserManager<IdentityUser> userManager, IConfiguration config, string key, string role)
    {
        var email = config[$"SeedUsers:{key}:Email"];
        var password = config[$"SeedUsers:{key}:Password"];

        // Niets ingesteld? Dan slaan we dit over (bijvoorbeeld in de tests).
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine($"[Seeder] Geen gegevens voor {key} gevonden in user-secrets, overgeslagen.");
            return;
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                // Bijvoorbeeld: wachtwoord voldoet niet aan de eisen van Identity
                Console.WriteLine($"[Seeder] {key} NIET aangemaakt: {string.Join(" ", result.Errors.Select(e => e.Description))}");
                return;
            }
            Console.WriteLine($"[Seeder] {key} aangemaakt: {email}");
        }
        else if (!await userManager.CheckPasswordAsync(user, password))
        {
            // Gebruiker bestond al, maar met een ander wachtwoord (bijv. user-secret later aangepast).
            // Voor deze LOKALE testgebruikers zetten we het wachtwoord gelijk aan de user-secret.
            await userManager.RemovePasswordAsync(user);
            var reset = await userManager.AddPasswordAsync(user, password);
            Console.WriteLine(reset.Succeeded
                ? $"[Seeder] Wachtwoord van {email} bijgewerkt naar de waarde uit user-secrets."
                : $"[Seeder] Wachtwoord van {email} NIET bijgewerkt: {string.Join(" ", reset.Errors.Select(e => e.Description))}");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
        Console.WriteLine($"[Seeder] {email} heeft de rol {role}.");
    }
}
