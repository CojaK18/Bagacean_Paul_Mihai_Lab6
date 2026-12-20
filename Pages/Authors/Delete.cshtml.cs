using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Authors;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
public class DeleteModel(LibraryContext db) : PageModel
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
        if (await db.Book.AnyAsync(b => b.AuthorID == id))
        {
            Item = item;
            ModelState.AddModelError("", "Modifică sau șterge întâi cărțile asociate.");
            return Page();
        }
        db.Authors.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
