using PortfolioApi.Dtos.Projects;

namespace PortfolioApi.Services;

// Het "contract" van de service: welke handelingen er zijn.
// De controller kent alleen deze interface, niet de uitwerking of de database.
public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDto?> GetByIdAsync(int id);             // null = bestaat niet
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
    Task<bool> UpdateAsync(int id, UpdateProjectDto dto); // false = bestaat niet
    Task<bool> DeleteAsync(int id);                       // false = bestaat niet
}
