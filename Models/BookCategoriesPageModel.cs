using Bagacean_Paul_Mihai_Lab6.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public abstract class BookCategoriesPageModel : PageModel
{
    [BindProperty]
    public int[] SelectedCategories { get; set; } = [];
    public List<AssignedCategoryData> AssignedCategoryDataList { get; private set; } = [];

    protected async Task PopulateAssignedCategoryData(LibraryContext db, Book book)
    {
        var ids = Request.Method == "POST"
            ? SelectedCategories.ToHashSet()
            : book.BookCategories.Select(c => c.CategoryID).ToHashSet();
        var categories = await db.Category.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();
        AssignedCategoryDataList = categories.Select(c =>
            new AssignedCategoryData(c.ID, c.CategoryName, ids.Contains(c.ID))).ToList();
    }

    protected async Task UpdateBookCategories(LibraryContext db, Book book)
    {
        var selected = SelectedCategories.ToHashSet();
        if (await db.Category.CountAsync(c => selected.Contains(c.ID)) != selected.Count)
        {
            ModelState.AddModelError("", "Categoria selectată nu mai există.");
            return;
        }

        foreach (var link in book.BookCategories.ToList())
            if (!selected.Remove(link.CategoryID))
                book.BookCategories.Remove(link);

        foreach (var id in selected)
            book.BookCategories.Add(new BookCategory { CategoryID = id });
    }
}
