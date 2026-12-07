using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Auth;
using PortfolioApi.Dtos.Blogposts;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

// HTTP-laag voor blogposts. Zelfde opbouw als ProjectsController.
[ApiController]
[Route("api/blogposts")]
public class BlogpostsController : ControllerBase
{
    private readonly IBlogpostService _service;

    public BlogpostsController(IBlogpostService service)
    {
        _service = service;
    }

    // GET /api/blogposts
    [HttpGet]
    public async Task<ActionResult<List<BlogpostDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET /api/blogposts/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BlogpostDto>> GetById(int id)
    {
        var blogpost = await _service.GetByIdAsync(id);
        if (blogpost is null) return NotFound();
        return Ok(blogpost);
    }

    // POST /api/blogposts
    // Alleen Editor of Admin (zonder login 401, als Gast 403)
    [Authorize(Policy = Policies.KanBewerken)]
    [HttpPost]
    public async Task<ActionResult<BlogpostDto>> Create(CreateBlogpostDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/blogposts/5
    // Alleen Editor of Admin (zonder login 401, als Gast 403)
    [Authorize(Policy = Policies.KanBewerken)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBlogpostDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // DELETE /api/blogposts/5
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
