namespace PetSweet.Dto;

[AutoMap(typeof(Kind), ReverseMap = true)]
public record KindDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public int SortIndex { get; init; }
}
