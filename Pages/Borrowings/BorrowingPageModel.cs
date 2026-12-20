using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Borrowings;


public abstract class BorrowingPageModel(LibraryContext db) : PageModel
{
    public Borrowing Item { get; set; } = new();
    public SelectList Members { get; private set; } = default!;
    public SelectList Books { get; private set; } = default!;

    protected IQueryable<Borrowing> Loans => db.Borrowing.AsNoTracking()
        .Where(x => User.IsInRole("Admin") || x.Member!.Email == User.Identity!.Name)
        .Include(x => x.Member).Include(x => x.Book).ThenInclude(b => b!.Author);

    protected async Task<IActionResult> LoadAsync(int id, bool edit = false)
    {
        var item = await Loans.FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        if (edit) await LoadOptionsAsync();
        return Page();
    }

    protected async Task LoadOptionsAsync()
    {
        Members = new SelectList(await db.Member.AsNoTracking().OrderBy(m => m.LastName)
            .ThenBy(m => m.FirstName).ToListAsync(), "ID", "FullName");
        Books = new SelectList(await db.Book.OrderBy(b => b.Title).Select(b => new
        {
            b.ID, Label = b.Title + " — " + b.Author!.FirstName + " " + b.Author.LastName
        }).ToListAsync(), "ID", "Label");
    }

    protected async Task<IActionResult> SaveAsync(int? id)
    {
        if (id.HasValue)
        {
            var existing = await db.Borrowing.FindAsync(id.Value);
            if (existing == null) return NotFound();
            Item = existing;
        }
        await TryUpdateModelAsync(Item, "Item", x => x.MemberID, x => x.BookID, x => x.ReturnDate);
        if (!await db.Member.AnyAsync(m => m.ID == Item.MemberID))
            ModelState.AddModelError("Item.MemberID", "Alege un membru existent.");
        if (!await db.Book.AnyAsync(b => b.ID == Item.BookID))
            ModelState.AddModelError("Item.BookID", "Alege o carte existentă.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }
        if (!id.HasValue) db.Borrowing.Add(Item);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }

    protected async Task<IActionResult> RemoveAsync(int id)
    {
        var loan = await db.Borrowing.FindAsync(id);
        if (loan == null) return NotFound();
        db.Borrowing.Remove(loan);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
