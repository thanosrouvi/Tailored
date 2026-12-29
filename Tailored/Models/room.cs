using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [MaxLength(255)]
        public string RoomName { get; set; }

        [ForeignKey("hotel")]
        public int HotelId { get; set; }

        public string RoomAbout { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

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
        public int NumberOfPeople { get; set; }
        public decimal Price { get; set; }

        // Προαιρετική ιδιότητα πλοήγησης
        [ValidateNever]
        public Hotel Hotel { get; set; }
        [ValidateNever]
        public ICollection<RoomImage> RoomImages { get; set; }

        [ValidateNever]
        public ICollection<RoomAvailability> RoomAvailabilities { get; set; }
    }
}
