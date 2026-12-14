using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace PetSweet;

public class AppDbContext(DbContextOptions options) : IdentityDbContext<User, Role, Guid>(options)
{

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public DbSet<Kind> Kinds => Set<Kind>();
    public DbSet<Entry> Entries => Set<Entry>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Province> Provinces => Set<Province>();
}
