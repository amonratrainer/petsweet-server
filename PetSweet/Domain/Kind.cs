using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetSweet.Domain;

public record Kind
{
    #region Scalar

    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int SortIndex { get; set; }

    #endregion

    #region Navigation

    public ICollection<Entry> Entries { get; init; } = [];

    #endregion
}

public record KindConfiguration : IEntityTypeConfiguration<Kind>
{
    public void Configure(EntityTypeBuilder<Kind> builder)
    {
        builder.ToTable("Kinds");
        builder.Property(p => p.Id).HasValueGenerator<AppIdValueGenerator>();

        builder
            .HasIndex(p => new { p.Name })
            .IsUnique(true);

        builder
            .Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .HasMany(p => p.Entries)
            .WithOne(p => p.Kind)
            .HasForeignKey(p => p.KindId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasData(
                new Kind { Id = Guid.Parse("{4E183CA9-6FB6-43B7-BCE9-99CB6A2E1584}"), Name = "Köpek", SortIndex = 2 },
                new Kind { Id = Guid.Parse("{8835B985-7613-4573-A5FC-A34A7E89A499}"), Name = "Kedi", SortIndex = 1 },
                new Kind { Id = Guid.Parse("{B285086C-19E4-4B45-9DD9-BB289D882565}"), Name = "Kuş", SortIndex = 3 }
            );
    }
}

