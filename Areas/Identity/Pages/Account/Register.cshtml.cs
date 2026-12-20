using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Areas.Identity.Pages.Account;


public class RegisterModel(UserManager<IdentityUser> users, LibraryIdentityContext identity, LibraryContext db) : PageModel
{
    [BindProperty] public Member Profile { get; set; } = new();
    [BindProperty, Required, DataType(DataType.Password), Display(Name = "Parolă")]
    public string Password { get; set; } = "";
    [BindProperty, Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Repetă parola")]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var user = new IdentityUser { UserName = Profile.Email, Email = Profile.Email };
        // Cele două contexte folosesc aceeași tranzacție pentru cont și profil.
        db.Database.SetDbConnection(identity.Database.GetDbConnection());
        await using var tx = await identity.Database.BeginTransactionAsync();
        await db.Database.UseTransactionAsync(tx.GetDbTransaction());
        var result = await users.CreateAsync(user, Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return Page();
        }
        var assignment = await users.AddToRoleAsync(user, "User");
        if (!assignment.Succeeded)
        {
            ModelState.AddModelError("", "Rolul de utilizator nu a putut fi atribuit.");
            return Page();
        }
        db.Member.Add(new Member
        {
            FirstName = Profile.FirstName, LastName = Profile.LastName,
            Email = Profile.Email, Adress = Profile.Adress, Phone = Profile.Phone
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Account"] = user.Id;
        TempData["Confirmation"] = await users.GenerateEmailConfirmationTokenAsync(user);
        return RedirectToPage("RegisterConfirmation");
    }
}
