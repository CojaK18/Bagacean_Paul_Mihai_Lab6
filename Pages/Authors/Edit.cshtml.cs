using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Authors;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
public class EditModel(LibraryContext db) : PageModel
{
    public Models.Authors Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Authors.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        await TryUpdateModelAsync(Item, "Item", x => x.FirstName, x => x.LastName);
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
