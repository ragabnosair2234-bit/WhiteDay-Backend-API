namespace WhiteDay.Api.Models
{
    public class WalletPayment
    {
        public int Transaction_Id { get; set; }
        public string Payment_Method { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Commission { get; set; }
        public decimal? Balance_After { get; set; }
        public DateTime Payment_Date { get; set; }
        public int Booking_Id { get; set; }
        public int User_Id { get; set; }
    }
}
