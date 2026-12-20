using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Security.Cryptography;

namespace Bagacean_Paul_Mihai_Lab6.Data;

public static class IdentitySetup
{
    public static async Task InitializeAsync(IServiceProvider services, bool createDemoAccounts)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));

        if (!createDemoAccounts) return;
        await CreateDemoAsync(services, "admin@gmail.com", "Admin", "Biblioteca", "Admin");
        await CreateDemoAsync(services, "ion.popescu@gmail.com", "Ion", "Popescu", "User");
    }

    private static async Task CreateDemoAsync(IServiceProvider services, string email,
        string firstName, string lastName, string role)
    {
        using var scope = services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var identity = scope.ServiceProvider.GetRequiredService<LibraryIdentityContext>();
        var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
        if (await users.FindByEmailAsync(email) != null)
        {
            Console.WriteLine($"Cont existent pentru {email}. Rolul și parola rămân neschimbate.");
            return;
        }

        db.Database.SetDbConnection(identity.Database.GetDbConnection());
        await using var tx = await identity.Database.BeginTransactionAsync();
        await db.Database.UseTransactionAsync(tx.GetDbTransaction());
        var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)) + "aA1!";
        var user = new IdentityUser { Email = email, UserName = email, EmailConfirmed = true };
        Check(await users.CreateAsync(user, password));
        Check(await users.AddToRoleAsync(user, role));
        db.Member.Add(new Member { FirstName = firstName, LastName = lastName, Email = email });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        Console.WriteLine($"Demo local {email} | {password}");
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
