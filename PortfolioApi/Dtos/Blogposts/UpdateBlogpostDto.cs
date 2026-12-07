using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos.Blogposts;

// Invoer-DTO voor PUT. Het Id komt uit de URL.
public class UpdateBlogpostDto
{
    [Required, MaxLength(150)]
    public string Titel { get; set; } = string.Empty;

    [Required]
    public string Inhoud { get; set; } = string.Empty;

    [Required]
    public DateTime? Publicatiedatum { get; set; }
}
