using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Tailored.Models;

public class RoomAvailability
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    [ForeignKey("Room")]
    public int RoomId { get; set; } // Foreign key to the Room table

    public DateTime StartDate { get; set; } // Start date of availability
    public DateTime EndDate { get; set; } // End date of availability

    // Navigation property
    public Room Room { get; set; }
}

