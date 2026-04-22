namespace WhiteDay.Api.Models
{
    public class BookingIncludes
    {
        public int Booking_Id { get; set; }
        public int Service_Id { get; set; }
        public int Quantity { get; set; }
        public decimal Unit_Price { get; set; }
    }
}
