using AutoMapper.Configuration.Annotations;

namespace PetSweet.Dto;

[AutoMap(typeof(Entry), ReverseMap = true)]
public record EntryDto
{
    public Guid Id { get; set; }

    public DateTimeOffset Date { get; set; }

    public Guid UserId { get; set; }

    public Guid KindId { get; set; }

    public int ProvinceId { get; set; }

    public bool IsEnabled { get; set; } = false;

    public string Headline { get; set; } = null!;

    public string Text { get; set; } = null!;

    [Ignore]
    public IFormFile? ImageFile { get; set; }
}
