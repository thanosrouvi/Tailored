using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class User // ✅ rename class to 'User' with capital U
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ✅ auto-increment
        public int ID { get; set; }

        [MaxLength(255)]
        public string Username { get; set; }

        [MaxLength(255)]
        public string Password { get; set; }
        [MaxLength(255)]
        public string VerifyPassword { get; set; }

        public int? Level { get; set; }

        [MaxLength(255)]
        public string Mail { get; set; }

        [MaxLength(255)]
        public string? Phone { get; set; }

        public DateTime? Dob { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        public Gender? Gender { get; set; }

        [MaxLength(255)]
        public string? Ethnicity { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
