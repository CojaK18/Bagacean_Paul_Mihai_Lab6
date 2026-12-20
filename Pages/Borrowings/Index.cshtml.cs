using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Borrowings;

public class IndexModel(LibraryContext db) : BorrowingPageModel(db)
{
    public List<Borrowing> Items { get; private set; } = [];
    public async Task OnGetAsync() => Items = await Loans.OrderBy(x => x.ReturnDate).ToListAsync();
}
