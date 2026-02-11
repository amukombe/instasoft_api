
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Models;

namespace PaymentsAPI.Interfaces
{
    public interface ITransactionService
    {
        SaveTranResp SaveTransaction(Transaction tran);
        void UpdateTransactionStatus(string tranId, string status, string? statusCode = null);
        void SaveRequest(string requestId, string requestType, string requestBody);
        void SaveResponse(string requestId, string responseBody);
    }
}
