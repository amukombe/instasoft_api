namespace PaymentsAPI.Shared.Models
{
    public class MTNSettings
    {
        public string Collection_SubscriptionKey { get; set; }
        public string DisBurs_SubscriptionKey { get; set; }
        public string BaseUri { get; set; }
        public string UserId { get; set; }
        public string UserSecretKey { get; set; }
    }
}
