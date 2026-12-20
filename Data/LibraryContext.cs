using Bagacean_Paul_Mihai_Lab6.Models;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab6.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();
    public DbSet<Authors> Authors => Set<Authors>();

    public DbSet<Category> Category => Set<Category>();
    public DbSet<BookCategory> BookCategory => Set<BookCategory>();

    public DbSet<Member> Member => Set<Member>();
    public DbSet<Borrowing> Borrowing => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Member>().HasIndex(m => m.Email).IsUnique();
        model.Entity<Borrowing>().HasOne(b => b.Book).WithMany(b => b.Borrowings)
            .HasForeignKey(b => b.BookID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Book>().HasOne(b => b.Publisher).WithMany(p => p.Books)
            .HasForeignKey(b => b.PublisherID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Publisher>().HasData(
            new Publisher { ID = 1, PublisherName = "Humanitas" },
            new Publisher { ID = 2, PublisherName = "Nemira" },
            new Publisher { ID = 3, PublisherName = "Arthur" });
        model.Entity<Book>().HasOne(b => b.Author).WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Authors>().HasData(
            new Authors { ID = 1, FirstName = "Mircea", LastName = "Cărtărescu" },
            new Authors { ID = 2, FirstName = "Frank", LastName = "Herbert" });
        model.Entity<Book>().HasData(
            new Book { ID = 1, Title = "Solenoid", PublisherID = 1, Price = 79.90m,
                PublishingDate = new DateTime(2015, 11, 18), AuthorID = 1 },
            new Book { ID = 2, Title = "Dune", PublisherID = 2, Price = 69.99m,
                PublishingDate = new DateTime(2021, 10, 1), AuthorID = 2 },
            new Book { ID = 3, Title = "Mântuitorul Dunei", PublisherID = 2, Price = 49.90m,
                PublishingDate = new DateTime(2022, 5, 12), AuthorID = 2 });

        model.Entity<BookCategory>().HasIndex(x => new { x.BookID, x.CategoryID }).IsUnique();
        model.Entity<Category>().HasData(
            new Category { ID = 1, CategoryName = "Literatură română" },
            new Category { ID = 2, CategoryName = "Fantastic" },
            new Category { ID = 3, CategoryName = "Science-fiction" },
            new Category { ID = 4, CategoryName = "Aventură" },
            new Category { ID = 5, CategoryName = "Istorie" });
        model.Entity<BookCategory>().HasData(
            new BookCategory { ID = 1, BookID = 1, CategoryID = 1 },
            new BookCategory { ID = 2, BookID = 1, CategoryID = 2 },
            new BookCategory { ID = 3, BookID = 2, CategoryID = 3 },
            new BookCategory { ID = 4, BookID = 2, CategoryID = 4 },
            new BookCategory { ID = 5, BookID = 3, CategoryID = 3 });
    }
}
