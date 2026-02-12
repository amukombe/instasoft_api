namespace PaymentsAPI.Shared.ApiResponses
{
    public class TransStatusResponse
    {
        public string financialTransactionId { get; set; }
        public string externalId { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public PayerResponse payer { get; set; }
        public string payerMessage { get; set; }
        public string payeeNote { get; set; }
        public string status { get; set; }
    }

    public class TransStatusResponse2
    {
        public string financialTransactionId { get; set; }
        public string externalId { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public PayerResponse payee { get; set; }
        public string payerMessage { get; set; }
        public string payeeNote { get; set; }
        public string status { get; set; }
    }

    public class PayerResponse
    {
        public string partyIdType { get; set; }
        public string partyId { get; set; }
    }
}
