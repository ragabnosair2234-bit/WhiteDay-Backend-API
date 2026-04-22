namespace WhiteDay.Api.Models
{
    public class Review
    {
        public int Review_Id { get; set; }
        public decimal Rate_Star { get; set; }
        public string? Comment { get; set; }
        public DateTime Created_At { get; set; }
        public int User_Id { get; set; }
        public int Service_Id { get; set; }
    }
}
