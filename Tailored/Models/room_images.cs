using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class RoomImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [ForeignKey("room")]
        public int RoomId { get; set; }

        [MaxLength(255)]
        public string ImagePath { get; set; }

        // Προαιρετική ιδιότητα πλοήγησης
        public Room Room { get; set; }
    }
}
