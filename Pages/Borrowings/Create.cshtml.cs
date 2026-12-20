using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Borrowings;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
public class CreateModel(LibraryContext db) : BorrowingPageModel(db)
{
    public Task OnGetAsync() => LoadOptionsAsync();
    public Task<IActionResult> OnPostAsync() => SaveAsync(null);
}
