namespace WhiteDay.Api.Models
{
    public class Service
    {
        public int Service_Id { get; set; }
        public string S_Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Media_Files { get; set; }
        public string Contact_Phone { get; set; } = string.Empty;
        public string? Contact_Email { get; set; }
        public decimal Price { get; set; }
        public string? City { get; set; }
        public string? Location { get; set; }
        public decimal Avg_Rating { get; set; }
        public int Review_Count { get; set; }
        public int User_Id { get; set; }
        public int T_Id { get; set; }
    }
}
