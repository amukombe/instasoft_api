namespace PaymentsAPI.Shared.Models
{
    public class TranResponse
    {
        public string Status { get; set; } = null!;
        public string StatusCode { get; set; } = null!;
        public string TranRef { get; set; }
    }
}
