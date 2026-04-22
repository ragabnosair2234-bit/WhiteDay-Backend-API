namespace WhiteDay.Api.Models
{
    public class Dispute
    {
        public int Dispute_Id { get; set; }
        public string Issue_Description { get; set; } = string.Empty;
        public string? Manager_Decision { get; set; }
        public DateTime Created_At { get; set; }
        public int User_Id { get; set; }
        public int Booking_Id { get; set; }
    }
}
