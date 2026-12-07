using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Auth;

namespace PortfolioApi.Controllers;

// Eigen registratie- en loginroutes, gebouwd met de UserManager en SignInManager van Identity.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // UserManager: gebruikers aanmaken, wachtwoord hashen, rollen toekennen
    private readonly UserManager<IdentityUser> _userManager;
    // SignInManager: wachtwoord controleren en de authenticatiecookie zetten
    private readonly SignInManager<IdentityUser> _signInManager;

    // Beide krijgen we via dependency injection (geregistreerd door AddIdentity in Program.cs)
    public AuthController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // POST /api/auth/register  -> 201, of 400 bij ongeldige invoer / bestaand e-mailadres / zwak wachtwoord
    // Registreren en inloggen gebeuren vóórdat er een sessie is, daarom hier geen CSRF-token nodig.
    [IgnoreAntiforgeryToken]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };

        // Maakt de gebruiker aan en slaat het wachtwoord GEHASHT op (nooit leesbaar)
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            // Bijv. "Passwords must have at least one digit" of "Email is already taken"
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        // Iedere nieuwe gebruiker krijgt ALTIJD de rol Gast. Editor/Admin kan hier nooit.
        await _userManager.AddToRoleAsync(user, Roles.Gast);

        return StatusCode(StatusCodes.Status201Created, new UserInfoDto(user.Email!, new List<string> { Roles.Gast }));
    }

    // POST /api/auth/login  -> 200 + authenticatiecookie (Set-Cookie), of 401 bij foute gegevens
    [IgnoreAntiforgeryToken]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        // Controleert het wachtwoord. Klopt het, dan zet Identity een cookie in de response.
        // In die cookie staan o.a. de rollen van de gebruiker (op het moment van inloggen).
        var result = await _signInManager.PasswordSignInAsync(
            dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded) return Unauthorized();

        return Ok();
    }

    // POST /api/auth/logout  -> 204, cookie wordt verwijderd
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return NoContent();
    }

    // GET /api/auth/me  -> 200 met e-mail en rollen, of 401 zonder geldige cookie
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserInfoDto>> Me()
    {
        // User = de ingelogde gebruiker die ASP.NET uit de cookie heeft gehaald
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new UserInfoDto(user.Email!, roles));
    }
}
