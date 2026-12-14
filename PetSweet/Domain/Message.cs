using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetSweet.Domain;

public record Message
{
    #region Scalar

    public Guid Id { get; set; }

    public DateTimeOffset Date { get; init; } = DateTimeOffset.UtcNow;

    public Guid SenderId { get; set; }

    public Guid ReceiverId { get; set; }

    public Guid EntryId { get; set; }

    public string Text { get; set; } = null!;

    #endregion

    #region Navigation

    public User? SenderUser { get; init; }

    public User? ReceiverUser { get; init; }

    public Entry? Entry { get; init; }

    #endregion
}

public record MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");
        builder.Property(p => p.Id).HasValueGenerator<AppIdValueGenerator>();

        builder
            .HasIndex(p => new { p.Date })
            .IsDescending(true)
            .IsUnique(false);
    }
}
