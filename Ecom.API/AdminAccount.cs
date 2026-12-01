using Ecom.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace Ecom.API;

internal static class AdminAccount
{
    public static async Task ConfigureAsync(IServiceProvider services, IConfiguration configuration)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrEmpty(password)) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            throw new InvalidOperationException("Renseignez Admin:Email et Admin:Password ensemble.");

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        if (!await roles.RoleExistsAsync("Admin"))
            Ensure(await roles.CreateAsync(new IdentityRole("Admin")));

        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new AppUser { Email = email, UserName = email, DispalyName = "Administration", EmailConfirmed = true };
            Ensure(await users.CreateAsync(user, password));
        }
        else if (await users.IsInRoleAsync(user, "Admin")) return;
        else if (!await users.CheckPasswordAsync(user, password))
            throw new InvalidOperationException("Un compte utilise déjà l’adresse administrateur. Vérifiez son mot de passe.");

        Ensure(await users.AddToRoleAsync(user, "Admin"));
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
