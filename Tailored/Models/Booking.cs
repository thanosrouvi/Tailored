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
        public int ID { get; set; } // Primary key

        [ForeignKey("Room")]
        public int RoomId { get; set; } // Foreign key to the Room table

        [ForeignKey("User")]
        public int UserId { get; set; } // Foreign key to the User table

        [Required]
        public DateTime StartDate { get; set; } // Booking start date

        [Required]
        public DateTime EndDate { get; set; } // Booking end date

        [Required]
        public DateTime BookingDate { get; set; } // Date when the booking was made

        // Navigation properties
        [ValidateNever]

        public Room Room { get; set; }
        [ValidateNever]

        public User User { get; set; }
    }
}
