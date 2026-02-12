using System.Globalization;
using System.IO;
using System.Text;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.ApiResponses;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using PaymentsAPI.Shared.Models;
using PaymentsAPI.Interfaces;
using Azure.Core;

namespace PaymentsAPI.Shared.BusinessLogic
{
    public class ProcessPayment
    {
        private readonly MTNSettings _settings;
        private readonly ITransactionService transvc;
        private readonly IWalletService wsvc;
        public ProcessPayment(IOptions<MTNSettings> options, ITransactionService _transactionService, IWalletService _wsvc)
        {
            _settings = options.Value;
            transvc = _transactionService;
            wsvc = _wsvc;
        }

        public async Task<TranResponse> RequestToPay(string walletid,decimal amount,string currency,string externalId,
     Party payer, string payerMessage,string payeeNote,Uri callbackUrl = null)
        {
            Transaction tran = new Transaction();
            tran.TransactionId = Guid.NewGuid().ToString();
            tran.MerchantId = "Main001";
            tran.WalletId = walletid;
            tran.FromAccount = payer.partyId;
            tran.Phone = payer.partyId;
            tran.TranType = TransactionType.T2W.ToString();
            tran.Amount = amount;
            tran.ToAccount = walletid;
            tran.CurrencyCode = currency;
            tran.TranCharge = 50;
            tran.PaymentType = "T2W";
            tran.FromNetwork = "MTN";
            tran.ToNetwork = "Wallet";
            SaveTranResp resp=transvc.SaveTransaction(tran);
            if (resp.StatusCode != "01")
                return new TranResponse {Status=resp.Status,StatusCode=resp.StatusCode };
            var transaction = new
            {
                amount = amount.ToString(CultureInfo.InvariantCulture),
                currency,
                externalId,
                payer,
                payerMessage,
                payeeNote
            };
            var requestJson = JsonSerializer.Serialize(transaction);
            transvc.SaveRequest(tran.TransactionId, "MTN_REQUEST_TO_PAY", requestJson);

            var accessToken = await CreateToken();

            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(_settings.BaseUri)
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "/collection/v1_0/requesttopay");

            // 4️⃣ REQUIRED HEADERS
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            request.Headers.Add("X-Reference-Id", tran.TransactionId.ToString());
            request.Headers.Add("X-Target-Environment", MomoEnvironment.sandbox.ToString());
            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.Collection_SubscriptionKey);

            if (callbackUrl != null)
            {
                request.Headers.Add("X-Callback-Url", callbackUrl.ToString());
            }

            request.Content = new StringContent(JsonSerializer.Serialize(transaction),
                Encoding.UTF8,
                "application/json");

            // 5️⃣ Send request
            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseToStore = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}\n{responseContent}";
            transvc.SaveResponse(tran.TransactionId, responseToStore);
            if (!response.IsSuccessStatusCode)
            {
                transvc.UpdateTransactionStatus(tran.TransactionId,"FAILED", ((int)response.StatusCode).ToString());
                //throw new HttpRequestException( $"RequestToPay failed. Status: {(int)response.StatusCode}, Response: {responseContent}");
                return new TranResponse { Status = "FAILED", StatusCode ="105" };
            }
            TranResponse tranresp = new TranResponse {Status="PENDING",StatusCode="01",TranRef=tran.TransactionId };

            return tranresp;
        }

        public async Task<TranResponse> Transfer(string walletid, decimal amount, string currency, string externalId,
     Party payee, string payerMessage, string payeeNote, Uri callbackUrl = null)
        {
            Transaction tran = new Transaction();
            tran.TransactionId = Guid.NewGuid().ToString();
            tran.MerchantId = "Main001";
            tran.WalletId = walletid;
            tran.FromAccount =walletid;
            tran.Phone = payee.partyId;
            tran.TranType = TransactionType.W2T.ToString();
            tran.Amount = amount;
            tran.ToAccount = payee.partyId;
            tran.CurrencyCode = currency;
            tran.TranCharge = 50;
            tran.PaymentType = "W2T";
            tran.FromNetwork = "";
            tran.ToNetwork = "MTN";
            SaveTranResp resp = transvc.SaveTransaction(tran);
            if (resp.StatusCode != "01")
                return new TranResponse { Status = resp.Status, StatusCode = resp.StatusCode };
            var transaction = new
            {
                amount = amount.ToString(CultureInfo.InvariantCulture),
                currency,
                externalId,
                payee,
                payerMessage,
                payeeNote
            };
            var requestJson = JsonSerializer.Serialize(transaction);
            transvc.SaveRequest(tran.TransactionId, "MTN_TRANSFER", requestJson);

            var accessToken = await CreateToken();

            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(_settings.BaseUri)
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "disbursement/v1_0/transfer");

            // 4️⃣ REQUIRED HEADERS
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            request.Headers.Add("X-Reference-Id", tran.TransactionId.ToString());
            request.Headers.Add("X-Target-Environment", MomoEnvironment.sandbox.ToString());
            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.DisBurs_SubscriptionKey);

            if (callbackUrl != null)
            {
                request.Headers.Add("X-Callback-Url", callbackUrl.ToString());
            }

            request.Content = new StringContent(JsonSerializer.Serialize(transaction),
                Encoding.UTF8,
                "application/json");

            // 5️⃣ Send request
            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseToStore = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}\n{responseContent}";
            transvc.SaveResponse(tran.TransactionId, responseToStore);
            if (!response.IsSuccessStatusCode)
            {
                transvc.UpdateTransactionStatus(tran.TransactionId, "FAILED", ((int)response.StatusCode).ToString());
                //throw new HttpRequestException( $"RequestToPay failed. Status: {(int)response.StatusCode}, Response: {responseContent}");
                return new TranResponse { Status = "FAILED", StatusCode = "105" };
            }
            TranResponse tranresp = new TranResponse { Status = "PENDING", StatusCode = "01", TranRef = tran.TransactionId };

            return tranresp;
        }


        public async Task<string> CreateApiKeyAsync(string subscriptionKey)
        {
            string ApiKeyUrl ="https://sandbox.momodeveloper.mtn.com/v1_0/apiuser/";

            if (string.IsNullOrWhiteSpace(subscriptionKey))
                throw new ArgumentException("Subscription key cannot be null or empty.", nameof(subscriptionKey));
            
            ApiKeyUrl += ""+subscriptionKey+ "/apikey";
            using var httpClient = new HttpClient();

            // Required MTN MoMo header
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key",subscriptionKey);
            using var response = await httpClient.PostAsync(ApiKeyUrl, null);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Failed to create API Key. Status: {(int)response.StatusCode}, Response: {json}"
                );
            }

            var apiKeyResponse = JsonSerializer.Deserialize<CreateApiKeyResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (string.IsNullOrWhiteSpace(apiKeyResponse?.ApiKey))
                throw new InvalidOperationException("API Key was not returned in the response.");

            return apiKeyResponse.ApiKey;
        }

        public async Task<string> CreateToken()
        {
            if (string.IsNullOrWhiteSpace(_settings.Collection_SubscriptionKey))
                throw new ArgumentException("Subscription key is required.", nameof(_settings.Collection_SubscriptionKey));
            if (string.IsNullOrWhiteSpace(_settings.UserId))
                throw new ArgumentException("API User ID is required.", nameof(_settings.UserId));

            if (string.IsNullOrWhiteSpace(_settings.UserSecretKey))
                throw new ArgumentException("API key is required.", nameof(_settings.UserSecretKey));

            using var httpClient = new HttpClient();

            // Required header
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _settings.Collection_SubscriptionKey);

            // Basic Auth → username = subscriptionKey, password = apiKey
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.UserId}:{_settings.UserSecretKey}"));

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            using var response = await httpClient.PostAsync(
                "https://sandbox.momodeveloper.mtn.com/collection/token/",
                null
            );

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Token creation failed. Status: {(int)response.StatusCode}, Response: {json}"
                );
            }

            var tokenResponse = JsonSerializer.Deserialize<CreateTokenResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (string.IsNullOrWhiteSpace(tokenResponse?.AccessToken))
                throw new InvalidOperationException("Access token not returned.");

            return tokenResponse.AccessToken;
        }

        public async Task<TransStatusResponse> GetCollectionTransactionStatus(string requestid)
        {
            if (string.IsNullOrWhiteSpace(_settings.Collection_SubscriptionKey))
                throw new ArgumentException("Subscription key is required.", nameof(_settings.Collection_SubscriptionKey));
            if (string.IsNullOrWhiteSpace(_settings.UserId))
                throw new ArgumentException("API User ID is required.", nameof(_settings.UserId));

            if (string.IsNullOrWhiteSpace(_settings.UserSecretKey))
                throw new ArgumentException("API key is required.", nameof(_settings.UserSecretKey));

            var accessToken = await CreateToken();
            if (string.IsNullOrWhiteSpace(accessToken))
                throw new ArgumentException("Access TOken is required.", nameof(_settings.UserSecretKey));
            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(_settings.BaseUri)
            };

            var request = new HttpRequestMessage(HttpMethod.Get,$"/collection/v1_0/requesttopay/{requestid}");

            // Required header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",accessToken);

            request.Headers.Add("X-Target-Environment", MomoEnvironment.sandbox.ToString());
            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.Collection_SubscriptionKey);
            
            var response = await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<TransStatusResponse>(json,new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        }

        public async Task<TransStatusResponse2> GetDisburbsementTransactionStatus(string requestid)
        {
            if (string.IsNullOrWhiteSpace(_settings.DisBurs_SubscriptionKey))
                throw new ArgumentException("Subscription key is required.", nameof(_settings.DisBurs_SubscriptionKey));
            if (string.IsNullOrWhiteSpace(_settings.UserId))
                throw new ArgumentException("API User ID is required.", nameof(_settings.UserId));

            if (string.IsNullOrWhiteSpace(_settings.UserSecretKey))
                throw new ArgumentException("API key is required.", nameof(_settings.UserSecretKey));

            var accessToken = await CreateToken();
            if (string.IsNullOrWhiteSpace(accessToken))
                throw new ArgumentException("Access Token is required.", nameof(_settings.UserSecretKey));
            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(_settings.BaseUri)
            };

            var request = new HttpRequestMessage(HttpMethod.Get, $"/disbursement/v1_0/transfer/{requestid}");

            // Required header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            request.Headers.Add("X-Target-Environment", MomoEnvironment.sandbox.ToString());
            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.DisBurs_SubscriptionKey);

            var response = await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<TransStatusResponse2>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        }

        public async Task<decimal> GetWalletBalance(string walletId)
        {
            decimal wacctbalance= 0;
            try
            {
                wacctbalance= await wsvc.GetWalletBalanceAsync(walletId);
            }
            catch
            { 
            
            }
            return wacctbalance;
        }

    }
}
