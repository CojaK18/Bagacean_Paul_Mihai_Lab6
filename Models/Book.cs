using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Book
{
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public int ID { get; set; }
    [Required, StringLength(200), Display(Name = "Book Title")]
    public string Title { get; set; } = "";
    [Display(Name = "Autor"), Range(1, int.MaxValue)]
    public int AuthorID { get; set; }
    public Authors? Author { get; set; }
    [DataType(DataType.Date), Display(Name = "Data publicării")]
    public DateTime PublishingDate { get; set; } = DateTime.Today;
    [Column(TypeName = "decimal(6, 2)"), Display(Name = "Preț (lei)"), Range(0, 9999.99)]
    public decimal Price { get; set; }
    [Display(Name = "Editură"), Range(1, int.MaxValue)]
    public int PublisherID { get; set; }
    public Publisher? Publisher { get; set; }
}
