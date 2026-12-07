using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos.Blogposts;

// Invoer-DTO voor POST. Geen Id: dat kiest de database.
public class CreateBlogpostDto
{
    [Required, MaxLength(150)]
    public string Titel { get; set; } = string.Empty;

    [Required]
    public string Inhoud { get; set; } = string.Empty;

    [Required]
    public DateTime? Publicatiedatum { get; set; }
}
