using System.Text.Json.Serialization;

namespace PaymentsAPI.Shared.ApiResponses
{
    public class CreateApiKeyResponse
    {
        [JsonPropertyName("apiKey")]
        public string ApiKey { get; set; }
    }
}
