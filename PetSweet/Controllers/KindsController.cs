using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PetSweet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KindsController(
    AppDbContext dbContext,
    IMapper mapper
    ) : ControllerBase
{
    [HttpGet()]
    public async Task<IEnumerable<KindDto>> Get()
    {
        var query = await dbContext
            .Kinds
            .OrderBy(p => p.SortIndex)
            .AsNoTracking()
            .ToListAsync();

        return query.Select(p => mapper.Map<KindDto>(p));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var query = await dbContext.Kinds.FindAsync(id);
        if (query is null)
            return BadRequest($"Kind with id {id} not found");

        return Ok(mapper.Map<KindDto>(query));

    }

    [HttpPost()]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Post([FromBody] KindDto kindDto)
    {
        var kind = mapper.Map<Kind>(kindDto);

        dbContext.Add(kind);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Put(Guid id, [FromBody] KindDto kindDto)
    {
        var kind = await dbContext.Kinds.FindAsync(id);
        if (kind is null)
            return BadRequest($"Kind with id {id} not found");
        mapper.Map(kindDto, kind);
        kind.Id = id;
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await dbContext.Kinds.Where(p => p.Id == id).ExecuteDeleteAsync();
        
        return NoContent();
    }
}
