using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Category
{
    public int ID { get; set; }
    [Required, StringLength(100), Display(Name = "Categorie")]
    public string CategoryName { get; set; } = "";
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
}
