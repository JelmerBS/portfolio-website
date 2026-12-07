using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers;

// Geeft de frontend een CSRF-token (antiforgery-token).
// De API zet tegelijk een bijbehorende antiforgery-cookie. Bij een schrijfactie
// controleert de API of het token in de header X-CSRF-TOKEN bij die cookie hoort.
// Een andere website kan dit token niet uitlezen, dus kan ook geen schrijfactie namens jou doen.
[ApiController]
[Route("api/security")]
public class SecurityController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;

    public SecurityController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    // GET /api/security/csrf  -> 200 { token: "..." }
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        Response.Headers.CacheControl = "no-store";
        return Ok(new { token = tokens.RequestToken });
    }
}
