namespace WhiteDay.Api.Models
{
    public class Booking
    {
        public int Booking_Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Booking_Date { get; set; }
        public DateTime? Delivery_Date { get; set; }
        public decimal Total_Amount { get; set; }
        public int User_Id { get; set; }
    }
}
