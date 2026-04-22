namespace WhiteDay.Api.Models
{
    public class ServiceDetail
    {
        public int Detail_Id { get; set; }
        public int Service_Id { get; set; }
        public string Detail_Key { get; set; } = string.Empty;
        public string Detail_Val { get; set; } = string.Empty;
    }
}
