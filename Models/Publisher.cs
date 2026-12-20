using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Publisher
{
    public int ID { get; set; }
    [Required, StringLength(120), Display(Name = "Editură")]
    public string PublisherName { get; set; } = "";

    [ScaffoldColumn(false)]
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
