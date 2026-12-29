using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tailored.Models
{
    public class User // ✅ μετονομασία της κλάσης σε 'User' με κεφαλαίο U
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ✅ αυτόματη αύξηση
        public int ID { get; set; }

        [MaxLength(255)]
        public string Username { get; set; }

        [MaxLength(255)]
        public string Password { get; set; }
        [NotMapped] // Μόνο για τον έλεγχο της φόρμας εγγραφής, δεν αποθηκεύεται στη βάση
        [MaxLength(255)]
        public string VerifyPassword { get; set; }

        public double? Level { get; set; }

        [MaxLength(255)]
        public string Mail { get; set; }

        [MaxLength(255)]
        public string? Phone { get; set; }

        public DateTime? Dob { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        public Gender? Gender { get; set; }

        public bool IsHotelier { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
