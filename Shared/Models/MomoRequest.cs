using Microsoft.AspNetCore.Mvc.RazorPages;
using PaymentsAPI.Shared.Classes;
using System.Globalization;

namespace PaymentsAPI.Shared.Models
{
    public class MomoRequest
    {
        public decimal Amount { get; init; }
        public string Currency { get; init; }
        public string ExternalId { get; init; }
        public Party Payer { get; init; }
        public string PayerMessage { get; init; }
        public string PayeeNote { get; init; }

        public MomoRequest(decimal amount, string currency,string externalId, Party payer, string payerMessage,
            string payeeNote)
        {
            Amount = amount;
            Currency = currency;
            ExternalId = externalId;
            Payer = payer;
            PayerMessage = payerMessage;
            PayeeNote = payeeNote;
        }
    }
}
