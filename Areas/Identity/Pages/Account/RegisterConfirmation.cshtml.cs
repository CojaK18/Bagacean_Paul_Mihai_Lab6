using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Areas.Identity.Pages.Account;


public class RegisterConfirmationModel(UserManager<IdentityUser> users) : PageModel
{
    public IActionResult OnGet() => TempData.Peek("Account") == null ? RedirectToPage("Login") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (TempData["Account"]?.ToString() is not string id || TempData["Confirmation"] is not string code)
            return BadRequest();
        var user = await users.FindByIdAsync(id);
        if (user == null || !(await users.ConfirmEmailAsync(user, code)).Succeeded)
            return BadRequest();
        return RedirectToPage("Login");
    }
}
