namespace WhiteDay.Api.Models
{
    public class CustomerBookingSummary
    {
        public string Customer_Name { get; set; } = string.Empty;
        public string Customer_Phone { get; set; } = string.Empty;
        public string Customer_Email { get; set; } = string.Empty;
        public int Booking_Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Booking_Date { get; set; }
        public DateTime? Delivery_Date { get; set; }
        public decimal Total_Amount { get; set; }
        public string Services_Booked { get; set; } = string.Empty;
    }
}