using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PetSweet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProvincesController(
    AppDbContext dbContext,
    IMapper mapper
    ) : ControllerBase
{

    [HttpGet()]
    public async Task<IActionResult> Get()
    {
        var query = await dbContext
            .Provinces
            .OrderBy(p => p.Id)
            .AsNoTracking()
            .ToListAsync();
        return Ok(query.Select(p => mapper.Map<ProvinceDto>(p)));
    }
}
