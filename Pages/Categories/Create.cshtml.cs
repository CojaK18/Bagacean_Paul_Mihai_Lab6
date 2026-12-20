using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Categories;

public class CreateModel(LibraryContext db) : PageModel
{
    public Category Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        await TryUpdateModelAsync(Item, "Item", x => x.CategoryName);
        if (!ModelState.IsValid)
        {
            return Page();
        }
        db.Category.Add(Item);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
