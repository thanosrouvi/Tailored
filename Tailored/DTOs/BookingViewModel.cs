namespace Tailored.DTOs
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public string RoomName { get; set; }
        public string HotelName { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
