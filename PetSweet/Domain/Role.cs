using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PetSweet.Domain;

public class Role : IdentityRole<Guid>
{
    public string DisplayName { get; set; } = null!;
}

public record RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.Property(p => p.Id).HasValueGenerator<AppIdValueGenerator>();

    }
}
