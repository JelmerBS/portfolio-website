using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Projects;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

// HTTP-laag: ontvangt het request, roept de service aan en kiest de statuscode.
// Deze controller kent GEEN DbContext en GEEN entiteiten, alleen DTO's en de service.
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _service;

    public ProjectsController(IProjectService service)
    {
        _service = service;
    }

    // GET /api/projects  -> 200 met lijst
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET /api/projects/5  -> 200 of 404
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _service.GetByIdAsync(id);
        if (project is null) return NotFound();
        return Ok(project);
    }

    // POST /api/projects  -> 201 Created + Location-header naar het nieuwe item
    // Alleen Editor of Admin (zonder login 401, als Gast 403)
    [Authorize(Policy = Policies.KanBewerken)]
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/projects/5  -> 204 of 404
    // Alleen Editor of Admin (zonder login 401, als Gast 403)
    [Authorize(Policy = Policies.KanBewerken)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProjectDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // DELETE /api/projects/5  -> 204 of 404
    // Alleen Editor of Admin (zonder login 401, als Gast 403)
    [Authorize(Policy = Policies.KanBewerken)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
