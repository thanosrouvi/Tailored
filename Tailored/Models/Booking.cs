using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; } // Πρωτεύον κλειδί

        [ForeignKey("Room")]
        public int RoomId { get; set; } // Ξένο κλειδί προς τον πίνακα Room

        [ForeignKey("User")]
        public int UserId { get; set; } // Ξένο κλειδί προς τον πίνακα User

        [Required]
        public DateTime StartDate { get; set; } // Ημερομηνία άφιξης

        [Required]
        public DateTime EndDate { get; set; } // Ημερομηνία αναχώρησης

        [Required]
        public DateTime BookingDate { get; set; } // Πότε έγινε η κράτηση

        // Ιδιότητες πλοήγησης
        [ValidateNever]

        public Room Room { get; set; }
        [ValidateNever]

        public User User { get; set; }
    }
}
