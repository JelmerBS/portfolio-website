using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos.Auth;

// Invoer voor POST /api/auth/register. Er zit bewust GEEN rol in:
// de client kan zichzelf dus nooit Editor of Admin maken.
public class RegisterDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
