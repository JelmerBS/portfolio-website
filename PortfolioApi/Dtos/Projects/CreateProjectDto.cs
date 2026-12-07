using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos.Projects;

// Invoer-DTO voor POST. Er zit bewust GEEN Id in: de database kiest het Id.
public class CreateProjectDto
{
    [Required, MaxLength(100)]
    public string Titel { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Beschrijving { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Categorie { get; set; } = string.Empty;

    [Url, MaxLength(300)]
    public string? GitHubUrl { get; set; }

    [Required]
    public DateTime? Datum { get; set; }
}
