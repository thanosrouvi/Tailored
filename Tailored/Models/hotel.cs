using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class Hotel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HotelId { get; set; }

        public int UserId { get; set; }

        public string HotelName { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }

        // Optional: Navigation property (if you want to set up relationship)
        [ValidateNever]
        public User User { get; set; }
    }
}
