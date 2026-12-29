using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Tailored.Models;

public class RoomAvailability
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    [ForeignKey("Room")]
    public int RoomId { get; set; } // Ξένο κλειδί προς τον πίνακα Room

    public DateTime StartDate { get; set; } // Έναρξη διαθεσιμότητας
    public DateTime EndDate { get; set; } // Λήξη διαθεσιμότητας

    // Ιδιότητα πλοήγησης
    public Room Room { get; set; }
}

