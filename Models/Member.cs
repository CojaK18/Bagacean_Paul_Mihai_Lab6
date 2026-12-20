using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Member
{
    public int ID { get; set; }
    [Required, Display(Name = "Prenume")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Introdu între 3 și 30 de caractere.")]
    [RegularExpression(@"^[A-ZĂÂÎȘȚ][a-zA-ZăâîșțĂÂÎȘȚ -]*$", ErrorMessage = "Prenumele trebuie să înceapă cu majusculă și să conțină doar litere, spații sau cratime.")]
    public string FirstName { get; set; } = "";
    [Required, Display(Name = "Nume")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Introdu între 3 și 30 de caractere.")]
    [RegularExpression(@"^[A-ZĂÂÎȘȚ][a-zA-ZăâîșțĂÂÎȘȚ -]*$", ErrorMessage = "Numele trebuie să înceapă cu majusculă și să conțină doar litere, spații sau cratime.")]
    public string LastName { get; set; } = "";
    [StringLength(70), Display(Name = "Adresă")]
    public string? Adress { get; set; }
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";
    [Display(Name = "Telefon")]
    [RegularExpression(@"^0[0-9]{3}([. -]?)[0-9]{3}\1[0-9]{3}$",
        ErrorMessage = "Telefonul trebuie să înceapă cu 0. Exemple acceptate: 0722-123-123, 0722.123.123, 0722 123 123 sau 0722123123.")]
    public string? Phone { get; set; }
    [Display(Name = "Nume complet")]
    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
