using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Data;

public class LibraryIdentityContext(DbContextOptions<LibraryIdentityContext> options)
    : IdentityDbContext<IdentityUser>(options);
