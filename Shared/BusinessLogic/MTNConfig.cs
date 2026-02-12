using System.Text;

namespace PaymentsAPI.Shared.BusinessLogic
{
    public class MTNConfig
    {
        private string _baseURL= new Uri("https://sandbox.momodeveloper.mtn.com").ToString();

        public string BaseURL
        {
            get => _baseURL;
            set
            {
                var item = new Uri(value);
                _baseURL = item.ToString();
            }
        }

        public string UserId { get; set; }
        public string UserSecret { get; set; }
        public string SubscriptionKey { get; set; }

        internal string ClientAuthToken
        {
            get
            {
                if (UserId == null) throw new Exception("User Id not set");
                if (UserSecret == null) throw new Exception("User secret not set");

                return System.Convert.ToBase64String(Encoding.UTF8.GetBytes($"{UserId}:{UserSecret}"));
            }
        }

        public MomoEnvironment Environment { get; set; } = MomoEnvironment.sandbox;
    }
}
