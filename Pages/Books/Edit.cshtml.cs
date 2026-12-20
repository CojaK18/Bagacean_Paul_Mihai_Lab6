using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Books;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
public class EditModel(LibraryContext db) : BookCategoriesPageModel
{
    public Book Item { get; set; } = new();

    private async Task LoadOptionsAsync()
    {
        await PopulateAssignedCategoryData(db, Item);
        ViewData["AuthorID"] = new SelectList(await db.Authors.OrderBy(a => a.LastName).ToListAsync(), "ID", "FullName");
        ViewData["PublisherID"] = new SelectList(await db.Publisher.OrderBy(p => p.PublisherName).ToListAsync(), "ID", "PublisherName");
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Book.Include(b => b.Author).Include(b => b.Publisher)
            .Include(b => b.BookCategories).ThenInclude(link => link.Category).AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Book.Include(b => b.BookCategories).FirstOrDefaultAsync(b => b.ID == id);
        if (item == null) return NotFound();
        Item = item;
        await TryUpdateModelAsync(Item, "Item", x => x.Title, x => x.AuthorID, x => x.PublisherID, x => x.PublishingDate, x => x.Price);
        if (!await db.Authors.AnyAsync(a => a.ID == Item.AuthorID))
            ModelState.AddModelError("Item.AuthorID", "Alege un autor existent.");
        if (!await db.Publisher.AnyAsync(p => p.ID == Item.PublisherID))
            ModelState.AddModelError("Item.PublisherID", "Alege o editură existentă.");
        if (decimal.Round(Item.Price, 2) != Item.Price)
            ModelState.AddModelError("Item.Price", "Folosește cel mult două zecimale.");
        await UpdateBookCategories(db, Item);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
