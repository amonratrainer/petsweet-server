using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetSweet.Domain;

public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = null!;

    public string? RefreshToken { get; set; }

    public ICollection<Entry> Entries { get; set; } = [];
    public ICollection<Message> SentMessages { get; set; } = [];
    public ICollection<Message> ReceivedMessages { get; set; } = [];
}

public record UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.Property(p => p.Id).HasValueGenerator<AppIdValueGenerator>();

        builder
           .HasMany(p => p.Entries)
           .WithOne(p => p.User)
           .HasForeignKey(p => p.UserId)
           .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(p => p.SentMessages)
            .WithOne(p => p.SenderUser)
            .HasForeignKey(p => p.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(p => p.ReceivedMessages)
            .WithOne(p => p.ReceiverUser)
            .HasForeignKey(p => p.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);


    }
}