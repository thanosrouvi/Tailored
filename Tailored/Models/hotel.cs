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

        // Προαιρετικό: ιδιότητα πλοήγησης για τη σχέση με τον User
        [ValidateNever]
        public User User { get; set; }
    }
}
