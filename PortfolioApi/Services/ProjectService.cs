using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Dtos.Projects;
using PortfolioApi.Entities;

namespace PortfolioApi.Services;

// Applicatielogica en datatoegang voor projecten.
// Hier (en alleen hier) wordt de entiteit Project omgezet naar/van DTO's.
public class ProjectService : IProjectService
{
    private readonly PortfolioDbContext _db;

    // Constructorinjectie: ASP.NET geeft automatisch de DbContext mee (geregistreerd in Program.cs)
    public ProjectService(PortfolioDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        // EF Core vertaalt deze LINQ naar SQL (SELECT ... FROM Projects ORDER BY Datum DESC)
        return await _db.Projects
            .AsNoTracking()
            .OrderByDescending(p => p.Datum)
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return project is null ? null : ToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        // DTO -> entiteit. Id vullen we niet in: SQL Server kiest het.
        var project = new Project
        {
            Titel = dto.Titel,
            Beschrijving = dto.Beschrijving,
            Categorie = dto.Categorie,
            GitHubUrl = dto.GitHubUrl,
            Datum = dto.Datum.Value
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();   // Hier gaat de INSERT echt naar de database

        return ToDto(project);          // Nu heeft project een Id
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project is null) return false;

        // EF Core houdt bij wat er verandert en maakt daar een UPDATE van
        project.Titel = dto.Titel;
        project.Beschrijving = dto.Beschrijving;
        project.Categorie = dto.Categorie;
        project.GitHubUrl = dto.GitHubUrl;
        project.Datum = dto.Datum.Value;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project is null) return false;

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        return true;
    }

    // Eén vaste plek voor de omzetting entiteit -> uitvoer-DTO
    private static ProjectDto ToDto(Project p) =>
        new(p.Id, p.Titel, p.Beschrijving, p.Categorie, p.GitHubUrl, p.Datum);
}
