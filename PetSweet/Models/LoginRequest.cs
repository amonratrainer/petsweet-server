namespace PetSweet.Models;

public record LoginRequest
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool IsPersistent { get; set; } = true;
}
