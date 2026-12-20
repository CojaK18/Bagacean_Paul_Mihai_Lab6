using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Authors
{
    public int ID { get; set; }
    [Required, StringLength(80), Display(Name = "Prenume")]
    public string FirstName { get; set; } = "";
    [Required, StringLength(80), Display(Name = "Nume")]
    public string LastName { get; set; } = "";
    [NotMapped, Display(Name = "Nume complet")]
    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
