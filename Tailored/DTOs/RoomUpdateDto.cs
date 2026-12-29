using System.ComponentModel.DataAnnotations;

namespace Tailored.DTOs
{
    public class RoomUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public string RoomType { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public bool IsAvailable { get; set; }

        // Προαιρετικό αρχείο, αν ο χρήστης θέλει να αλλάξει τη φωτογραφία
        public IFormFile? Image { get; set; }
    }

}
