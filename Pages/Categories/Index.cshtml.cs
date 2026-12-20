using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Bagacean_Paul_Mihai_Lab6.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Categories;

public class IndexModel(LibraryContext db) : PageModel
{
    public CategoryIndexData CategoryData { get; } = new();
    public List<Category> Items => CategoryData.Categories;
    public Category? Selected { get; private set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        CategoryData.Categories = await db.Category.AsNoTracking()
            .OrderBy(item => item.CategoryName).ToListAsync();
        if (id == null) return Page();

        Selected = Items.FirstOrDefault(item => item.ID == id.Value);
        if (Selected == null) return NotFound();

        CategoryData.Books = await db.Book.AsNoTracking()
            .Where(book => book.BookCategories.Any(link => link.CategoryID == id.Value))
            .Include(book => book.Author)
            .OrderBy(book => book.Title).ToListAsync();
        return Page();
    }
}
