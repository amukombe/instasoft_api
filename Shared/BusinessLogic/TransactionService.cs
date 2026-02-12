using Microsoft.Data.SqlClient;
using System.Data;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Models;
using PaymentsAPI.Interfaces;
using Azure.Core;

namespace PaymentsAPI.Shared.BusinessLogic
{
    public class TransactionService:ITransactionService
    {
        private readonly string _connStr;
        private readonly ErrorHandler errorHandler;

        public TransactionService(IConfiguration configuration, ErrorHandler _errorHandler)
        {
            _connStr = configuration.GetConnectionString("Constr")?? throw new InvalidOperationException("Missing connection string: Constr");
            errorHandler = _errorHandler;
        }

        public SaveTranResp SaveTransaction(Transaction tran)
        {

            SaveTranResp resp = new SaveTranResp();
            if (tran == null) throw new ArgumentNullException(nameof(tran));
            string tranref = "";
            try
            {
                using var sqlconn = new SqlConnection(_connStr);
                using var comm = new SqlCommand("SaveTransaction", sqlconn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 40000
                };

                comm.Parameters.AddWithValue("@TranId", tran.TransactionId);
                comm.Parameters.AddWithValue("@MerchantId", tran.MerchantId);
                comm.Parameters.AddWithValue("@WalletId",tran.WalletId);
                comm.Parameters.AddWithValue("@FromAccount", tran.FromAccount);
                comm.Parameters.AddWithValue("@Phone", tran.Phone);
                comm.Parameters.AddWithValue("@TranType", tran.TranType);
                comm.Parameters.AddWithValue("@Amount", tran.Amount);
                comm.Parameters.AddWithValue("@ToAccount", tran.ToAccount);
                comm.Parameters.AddWithValue("@Currency", tran.CurrencyCode);
                comm.Parameters.AddWithValue("@TranCharge", tran.TranCharge);
                comm.Parameters.AddWithValue("@PaymentType", tran.PaymentType);
                comm.Parameters.AddWithValue("@FromNetwork", tran.FromNetwork);
                comm.Parameters.AddWithValue("@ToNetwork", tran.ToNetwork);
                sqlconn.Open();
                object? scalar = comm.ExecuteScalar();
                var tranRef = scalar?.ToString();
                resp.TranRef = tranRef??"";
                resp.Status = "PENDING";
                resp.StatusCode = "01";
            }
            catch (SqlException sqlEx)
            {
                resp.Status = "FAILED";
                resp.StatusCode = "10";
                // Duplicate error from RAISERROR usually comes through as Number = 50000
                if (sqlEx.Number == 50000)
                    throw new ApplicationException(sqlEx.Message);

                errorHandler.LogFileError($"SQL ERROR {sqlEx.Number}: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                resp.Status = "FAILED";
                resp.StatusCode = "11";
                errorHandler.LogFileError(
                    $"METHOD: SaveTransaction TranId: {tran.TransactionId} VendorId: {tran.MerchantId} DATE TIME: {DateTime.Now} EXCEPTION: {ex.Message}"
                );
                throw;
            }

            return resp;
        }

        public void UpdateTransactionStatus(string tranId, string status, string? statusCode = null)
        {
            using var sqlconn = new SqlConnection(_connStr);
            using var comm = new SqlCommand("UpdateTransactionStatus", sqlconn)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 40000
            };

            comm.Parameters.AddWithValue("@TranId", tranId);
            comm.Parameters.AddWithValue("@Status", status);
            comm.Parameters.AddWithValue("@StatusCode", (object?)statusCode ?? DBNull.Value);

            sqlconn.Open();
            comm.ExecuteNonQuery();
        }

        public void SaveRequest(string requestId, string requestType, string requestBody)
        {
            try
            {
                using var sqlconn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("SaveRequestLog", sqlconn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 40000
                };

                cmd.Parameters.AddWithValue("@RequestId", requestId);
                cmd.Parameters.AddWithValue("@RequestType", requestType);
                cmd.Parameters.AddWithValue("@Request", requestBody);

                sqlconn.Open();
                cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                errorHandler.LogFileError($"METHOD: SaveRequestLog RequestId:{requestId} EX:{ex.Message}");
            }
        }

        public void SaveResponse(string requestId, string responseBody)
        {
            try
            {
                using var sqlconn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("UpdateRequestLogResponse", sqlconn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 40000
                };

                cmd.Parameters.AddWithValue("@RequestId ", requestId);
                cmd.Parameters.AddWithValue("@Response ", responseBody);

                sqlconn.Open();
                cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                errorHandler.LogFileError($"METHOD: UpdateRequestLogResponse RequestId:{requestId} EX:{ex.Message}");
            }
        }
    }
}
