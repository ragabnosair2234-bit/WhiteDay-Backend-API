namespace WhiteDay.Api.Models
{
    public class PlatformContact
    {
        public int Contact_Id { get; set; }
        public string Platform_Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
