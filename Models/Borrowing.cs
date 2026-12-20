using System.ComponentModel.DataAnnotations;

namespace Bagacean_Paul_Mihai_Lab6.Models;

public class Borrowing
{
    public int ID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Membru")]
    public int MemberID { get; set; }
    public Member? Member { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Carte")]
    public int BookID { get; set; }
    public Book? Book { get; set; }
    [DataType(DataType.Date), Display(Name = "Data returnării")]
    public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(14);
}
