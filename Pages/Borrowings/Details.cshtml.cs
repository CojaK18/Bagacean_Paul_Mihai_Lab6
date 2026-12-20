using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Borrowings;

public class DetailsModel(LibraryContext db) : BorrowingPageModel(db)
{
    public Task<IActionResult> OnGetAsync(int id) => LoadAsync(id);
}
