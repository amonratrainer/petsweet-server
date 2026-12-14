using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace PetSweet;

public static class AppExtensions
{

    public static async Task<IApplicationBuilder> UsePetSweet(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        using var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        using var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        using var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var env = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

        await dbContext.Database.MigrateAsync();

        new[]
        {
            new Role { Name = "Administrator", DisplayName = "Yönetici" },
            new Role { Name = "Member", DisplayName = "Üye" }
        }.ToList().ForEach(role =>
        {
            roleManager.CreateAsync(role).Wait();
        });

        {
            var user = new User
            {
                UserName = configuration["DefaultUser:UserName"],
                Name = configuration["DefaultUser:Name"]!,
                Email = configuration["DefaultUser:Email"],
                EmailConfirmed = true
            };
            if (await userManager.FindByNameAsync(user.UserName!) is null)
            {
                await userManager.CreateAsync(user, configuration["DefaultUser:Password"]!);
                await userManager.AddToRoleAsync(user, "Administrator");
            }
        }

        if (env.IsDevelopment())
        {
            {
                var user = new User
                {
                    UserName = "ali@test.com",
                    Name = "Ali Yıldız",
                    Email = "ali@test.com",
                    EmailConfirmed = true
                };
                if (await userManager.FindByNameAsync(user.UserName!) is null)
                {
                    await userManager.CreateAsync(user, "1");
                    await userManager.AddToRoleAsync(user, "Member");
                }
            }

            {
                var user = new User
                {
                    UserName = "ayse@test.com",
                    Name = "Ayşe Yıldız",
                    Email = "ayse@test.com",
                    EmailConfirmed = true
                };
                if (await userManager.FindByNameAsync(user.UserName!) is null)
                {
                    await userManager.CreateAsync(user, "1");
                    await userManager.AddToRoleAsync(user, "Member");
                }
            }
        }


        return app;
    }

}

public class AppIdValueGenerator : Microsoft.EntityFrameworkCore.ValueGeneration.ValueGenerator<Guid>
{
    public override bool GeneratesTemporaryValues => false;

    public override Guid Next(EntityEntry entry)
    {
        var guid = Guid.CreateVersion7();
        entry.Property("Id").CurrentValue = guid;
        return guid;
    }
}
