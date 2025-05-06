// DTOs/RegisterRequest.cs
using System;

namespace Tailored.DTOs
{
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Mail { get; set; }
        public string Phone { get; set; }
        public DateTime? Dob { get; set; }
        public string Address { get; set; }
        public int Gender { get; set; }
        public string Ethnicity { get; set; }
    }
}
