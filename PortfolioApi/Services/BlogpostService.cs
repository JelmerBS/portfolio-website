using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Dtos.Blogposts;
using PortfolioApi.Entities;

namespace PortfolioApi.Services;

// Applicatielogica en datatoegang voor blogposts. Zelfde opbouw als ProjectService.
public class BlogpostService : IBlogpostService
{
    private readonly PortfolioDbContext _db;

    public BlogpostService(PortfolioDbContext db)
    {
        _db = db;
    }

    public async Task<List<BlogpostDto>> GetAllAsync()
    {
        return await _db.Blogposts
            .AsNoTracking()
            .OrderByDescending(b => b.Publicatiedatum)   // nieuwste blog eerst
            .Select(b => ToDto(b))
            .ToListAsync();
    }

    public async Task<BlogpostDto?> GetByIdAsync(int id)
    {
        var blogpost = await _db.Blogposts.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        return blogpost is null ? null : ToDto(blogpost);
    }

    public async Task<BlogpostDto> CreateAsync(CreateBlogpostDto dto)
    {
        var blogpost = new Blogpost
        {
            Titel = dto.Titel,
            Inhoud = dto.Inhoud,
            Publicatiedatum = dto.Publicatiedatum.Value
        };

        _db.Blogposts.Add(blogpost);
        await _db.SaveChangesAsync();

        return ToDto(blogpost);
    }

    public async Task<bool> UpdateAsync(int id, UpdateBlogpostDto dto)
    {
        var blogpost = await _db.Blogposts.FindAsync(id);
        if (blogpost is null) return false;

        blogpost.Titel = dto.Titel;
        blogpost.Inhoud = dto.Inhoud;
        blogpost.Publicatiedatum = dto.Publicatiedatum.Value;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var blogpost = await _db.Blogposts.FindAsync(id);
        if (blogpost is null) return false;

        _db.Blogposts.Remove(blogpost);
        await _db.SaveChangesAsync();
        return true;
    }

    // Eén vaste plek voor de omzetting entiteit -> uitvoer-DTO
    private static BlogpostDto ToDto(Blogpost b) =>
        new(b.Id, b.Titel, b.Inhoud, b.Publicatiedatum);
}
