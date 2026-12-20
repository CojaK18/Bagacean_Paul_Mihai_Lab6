using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Bagacean_Paul_Mihai_Lab6.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Publishers;

public class IndexModel(LibraryContext db) : PageModel
{
    public PublisherIndexData PublisherData { get; } = new();
    public List<Publisher> Items => PublisherData.Publishers;
    public Publisher? Selected { get; private set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        PublisherData.Publishers = await db.Publisher.AsNoTracking()
            .OrderBy(item => item.PublisherName).ToListAsync();
        if (id == null) return Page();

        Selected = Items.FirstOrDefault(item => item.ID == id.Value);
        if (Selected == null) return NotFound();

        PublisherData.Books = await db.Book.AsNoTracking()
            .Where(book => book.PublisherID == id.Value)
            .Include(book => book.Author)
            .OrderBy(book => book.Title).ToListAsync();
        return Page();
    }
}
