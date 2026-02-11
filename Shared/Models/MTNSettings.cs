namespace PaymentsAPI.Shared.Models
{
    public class MTNSettings
    {
        public string SubscriptionKey { get; set; }
        public string BaseUri { get; set; }
        public string UserId { get; set; }
        public string UserSecretKey { get; set; }
    }
}
