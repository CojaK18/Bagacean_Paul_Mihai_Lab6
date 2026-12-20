using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Publishers;

public class EditModel(LibraryContext db) : PageModel
{
    public Publisher Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Publisher.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Publisher.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        await TryUpdateModelAsync(Item, "Item", x => x.PublisherName);
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index", new { id = (int?)null });
    }
}
