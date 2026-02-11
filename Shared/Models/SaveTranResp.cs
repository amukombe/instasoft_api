namespace PaymentsAPI.Shared.Models
{
    public class SaveTranResp
    {
        public string Status { get; set; } = null!;
        public string StatusCode { get; set; }
        public string TranRef { get; set; }
    }
}
