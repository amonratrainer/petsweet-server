using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetSweet.Domain;

public record Entry
{

    #region Scalar

    public Guid Id { get; set; }

    public DateTimeOffset Date { get; set; }

    public Guid UserId { get; set; }

    public Guid KindId { get; set; }

    public int ProvinceId { get; set; }

    public bool IsEnabled { get; set; } = false;

    public string Headline { get; set; } = null!;

    public string Text { get; set; } = null!;


    #endregion

    #region Navigation

    public User? User { get; init; }

    public Kind? Kind { get; init; }

    public Province? Province { get; set; }

    public ICollection<Message> Messages { get; init; } = [];

    #endregion
}


public record EntryConfiguration : IEntityTypeConfiguration<Entry>
{
    public void Configure(EntityTypeBuilder<Entry> builder)
    {
        builder.ToTable("Entries");
        builder.Property(p => p.Id).HasValueGenerator<AppIdValueGenerator>();

        builder
            .HasIndex(p => new { p.Date })
            .IsDescending(true)
            .IsUnique(false);

        builder
            .HasIndex(p => new { p.Headline })
            .IsUnique(false);

        builder
            .Property(p => p.Headline)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .HasMany(p => p.Messages)
            .WithOne(p => p.Entry)
            .HasForeignKey(p => p.EntryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}