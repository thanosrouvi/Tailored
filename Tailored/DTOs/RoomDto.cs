namespace Tailored.DTOs
{
    public class RoomDto
    {
        public int ID { get; set; }
        public string RoomName { get; set; }
        public string RoomAbout { get; set; } // Προστέθηκε για να διορθωθεί το σφάλμα CS0117  
        public decimal Price { get; set; } // Προστέθηκε για να διορθωθεί το σφάλμα CS0117  
        public int NumberOfPeople { get; set; } // Προστέθηκε για να διορθωθεί το σφάλμα CS0117  
        public string HotelName { get; set; } // Προστέθηκε για να διορθωθεί το σφάλμα CS0117  
        public string Location { get; set; } // Προστέθηκε για να διορθωθεί το σφάλμα CS0117  
        public List<string> RoomImagePaths { get; set; }
    }

}
