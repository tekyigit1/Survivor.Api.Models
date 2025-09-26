using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Api.Data;
using Survivor.Api.Models;

namespace Survivor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly SurvivorDbContext _db;
    public CategoriesController(SurvivorDbContext db) => _db = db;

    // GET /api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Categories.AsNoTracking().ToListAsync());

    // GET /api/categories/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        return cat is null ? NotFound() : Ok(cat);
    }

    // POST /api/categories
    [HttpPost]
    public async Task<IActionResult> Create(Category c)
    {
        _db.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    // PUT /api/categories/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category c)
    {
        if (id != c.Id) return BadRequest();
        var exists = await _db.Categories.AnyAsync(x => x.Id == id);
        if (!exists) return NotFound();

        c.ModifiedDate = DateTime.UtcNow;
        _db.Entry(c).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/categories/{id}  (soft delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat is null) return NotFound();

        cat.IsDeleted = true;
        cat.ModifiedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
