using Filipunk.Cms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Filipunk.Cms.Infrastructure.Services;

public class SeedService(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<SeedService> logger)
{
    public async Task SeedAsync()
    {
        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            logger.LogInformation("Role Admin vytvorena.");
        }

        var adminEmail = configuration["AdminUser:Email"]
            ?? throw new InvalidOperationException("Chybí konfigurace 'AdminUser:Email' (user-secrets / proměnná prostředí).");
        var adminPassword = configuration["AdminUser:Password"]
            ?? throw new InvalidOperationException("Chybí konfigurace 'AdminUser:Password' (user-secrets / proměnná prostředí).");

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var user = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Admin");
                logger.LogInformation("Admin user vytvoren: {Email}", adminEmail);
            }
            else
            {
                logger.LogError("Chyba pri vytvareni admin usera: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.Add(new Domain.Entities.Category { Name = "Obecné", Slug = "obecne" });
            await context.SaveChangesAsync();
            logger.LogInformation("Vychozi kategorie vytvorena.");
        }

        if (!await context.SiteSettings.AnyAsync())
        {
            context.SiteSettings.Add(new Domain.Entities.SiteSettings
            {
                AvailabilityStatus = Domain.Entities.AvailabilityStatus.Available
            });
            await context.SaveChangesAsync();
            logger.LogInformation("Vychozi nastaveni webu vytvoreno.");
        }
    }
}
