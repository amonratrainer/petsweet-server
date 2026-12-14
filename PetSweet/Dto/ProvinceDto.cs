namespace PetSweet.Dto;

[AutoMap(typeof(Province), ReverseMap = true)]
public class ProvinceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}
