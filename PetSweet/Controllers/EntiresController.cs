using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PetSweet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntiresController(
    AppDbContext dbContext,
    UserManager<User> userManager,
    IMapper mapper
    ) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromForm] EntryDto model)
    {
        var userName = User.Identity!.Name!;
        var user = await userManager.FindByNameAsync(userName);

        if (user is null)
            return Unauthorized("User not found");

        var item = mapper.Map<Entry>(model);
        item.UserId = user.Id;
        item.Date = DateTimeOffset.UtcNow;
        item.IsEnabled = false;

        dbContext.Entries.Add(item);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }


}
