using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace PetSweet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntiresController(
    AppDbContext dbContext,
    IMapper mapper
    ) : ControllerBase
{


    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromForm] EntryDto model)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var item = mapper.Map<Entry>(model);
        item.UserId = userId;
        item.Date = DateTimeOffset.UtcNow;
        item.IsEnabled = false;

        dbContext.Entries.Add(item);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Put(Guid id, [FromForm] EntryDto model)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var item = await dbContext.Entries.SingleOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        mapper.Map(model, item);
        dbContext.Entries.Update(item!);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var item = await dbContext.Entries.SingleOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (item is null)
            return NotFound("Entry not found");

        dbContext.Entries.Remove(item);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
