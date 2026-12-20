using Bagacean_Paul_Mihai_Lab6.Data;
using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Pages.Authors;

public class IndexModel(LibraryContext db) : PageModel
{
    public List<Models.Authors> Items { get; set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Authors.AsNoTracking();
        Items = await query.OrderBy(x => x.LastName).ToListAsync();
    }
}
