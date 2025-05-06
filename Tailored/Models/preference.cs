using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class Preference
    {
        [Key] // The ID serves as both the primary key and foreign key
        public int ID { get; set; }

        [MaxLength(255)]
        public string RoomSize { get; set; }

        [MaxLength(255)]
        public string ViewOfTheRoom { get; set; }

        public string Parking { get; set; }

        public string Breakfast { get; set; }

        public string Accessibility { get; set; }

        public string Fireplace { get; set; }

        public string Jacuzzi { get; set; }

        public string Pool { get; set; }

        public string Diner { get; set; }
        public string Balcony { get; set; }

        public string PartyAllowance { get; set; }

        // Foreign key property
        [ForeignKey("User")]
        public int UserID { get; set; }

        // Navigation property
        [ValidateNever]
        public User User { get; set; }
    }
}

