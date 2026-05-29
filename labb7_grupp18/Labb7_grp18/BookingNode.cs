namespace Labb7_grp18
{
    public class BookingNode
    {
        // tiden för bokningen
        public DateTime Time { get; set; }

         // namnet på patienten
        public string PatientName { get; set; }

          // vänster barn är tidigare tid
        public BookingNode Left { get; set; }

         // Höger barn är senare tid
        public BookingNode Right { get; set; }

        //konstruktor som skapar en ny bokning
        public BookingNode(DateTime time, string patientName)
        {
            Time = time;
            PatientName = patientName;
        }
    }
}