using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos.Projects;

// Invoer-DTO voor PUT. Het Id komt uit de URL (PUT /api/projects/{id}), niet uit de body.
public class UpdateProjectDto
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
