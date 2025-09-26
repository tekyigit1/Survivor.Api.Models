using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Api.Data;
using Survivor.Api.Models;

namespace Survivor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompetitorsController : ControllerBase
{
    private readonly SurvivorDbContext _db;
    public CompetitorsController(SurvivorDbContext db) => _db = db;

    // GET /api/competitors
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Competitors.AsNoTracking().ToListAsync());

    // GET /api/competitors/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var c = await _db.Competitors
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        return c is null ? NotFound() : Ok(c);
    }

    // GET /api/competitors/category/{categoryId}
    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var list = await _db.Competitors
            .Where(x => x.CategoryId == categoryId)
            .AsNoTracking()
            .ToListAsync();

        return Ok(list);
    }

    // POST /api/competitors
    [HttpPost]
    public async Task<IActionResult> Create(Competitor c)
    {
        _db.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    // PUT /api/competitors/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Competitor c)
    {
        if (id != c.Id) return BadRequest();
        var exists = await _db.Competitors.AnyAsync(x => x.Id == id);
        if (!exists) return NotFound();

        c.ModifiedDate = DateTime.UtcNow;
        _db.Entry(c).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/competitors/{id}  (soft delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Competitors.FindAsync(id);
        if (c is null) return NotFound();

        c.IsDeleted = true;
        c.ModifiedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
