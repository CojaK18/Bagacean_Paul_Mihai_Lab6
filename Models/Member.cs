using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Member
{
    public int ID { get; set; }
    [Required, Display(Name = "Prenume")]
    public string FirstName { get; set; } = "";
    [Required, Display(Name = "Nume")]
    public string LastName { get; set; } = "";
    [Display(Name = "Adresă")]
    public string? Adress { get; set; }
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }
    [Display(Name = "Nume complet")]
    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
