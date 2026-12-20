using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Categories;

public class DeleteModel(LibraryContext db) : PageModel
{
    public Category Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Category.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Category.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.BookCategory.AnyAsync(b => b.CategoryID == id))
        {
            Item = item;
            ModelState.AddModelError("", "Debifează întâi categoria la cărțile asociate.");
            return Page();
        }
        db.Category.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToPage("Index", new { id = (int?)null });
    }
}
