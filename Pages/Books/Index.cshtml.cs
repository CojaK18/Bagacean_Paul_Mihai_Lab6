using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Books;

public class IndexModel(LibraryContext db) : PageModel
{
    public BookData BookD { get; } = new();
    public List<Book> Items => BookD.Books;

    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }
    public SelectList Authors { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? SortOrder { get; set; }
    public string TitleSort => SortOrder is "author" or "author_desc" or "title_desc" ? "title" : "title_desc";
    public string AuthorSort => SortOrder == "author" ? "author_desc" : "author";

    public async Task OnGetAsync()
    {
        var query = db.Book.Include(b => b.Author).Include(b => b.Publisher)
            .Include(b => b.BookCategories).ThenInclude(link => link.Category).AsNoTracking();
        Authors = new SelectList(await db.Authors.OrderBy(a => a.LastName).ToListAsync(), "ID", "FullName");
        if (AuthorID.HasValue)
            query = query.Where(b => b.AuthorID == AuthorID);

        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            var term = SearchString.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(term) ||
                (b.Author!.FirstName + " " + b.Author.LastName).ToLower().Contains(term));
        }

        var sorted = SortOrder switch
        {
            "title_desc" => query.OrderByDescending(b => b.Title),
            "author" => query.OrderBy(b => b.Author!.FirstName).ThenBy(b => b.Author!.LastName).ThenBy(b => b.Title),
            "author_desc" => query.OrderByDescending(b => b.Author!.FirstName).ThenByDescending(b => b.Author!.LastName).ThenBy(b => b.Title),
            _ => query.OrderBy(b => b.Title)
        };
        BookD.Books = await sorted.ThenBy(b => b.ID).ToListAsync();
    }
}
