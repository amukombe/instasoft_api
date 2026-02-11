using Microsoft.Data.SqlClient;
using System.Data;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Models;
using PaymentsAPI.Interfaces;
using Microsoft.Extensions.Configuration;

namespace PaymentsAPI.Shared.BusinessLogic
{
    public class WalletService:IWalletService
    {
        private readonly string _connStr;
        private readonly ErrorHandler errorHandler;
        public WalletService(IConfiguration configuration, ErrorHandler _errorHandler) 
        {
            _connStr = configuration.GetConnectionString("Constr") ?? throw new InvalidOperationException("Missing connection string: Constr");
            errorHandler = _errorHandler;
        }


        public async Task<decimal> GetWalletBalanceAsync(string walletId)
        {
            decimal balance = 0;
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("GetWalletBalance", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 40000
                };

                cmd.Parameters.AddWithValue("@WalletId", walletId);

                await conn.OpenAsync();
                var scalar = await cmd.ExecuteScalarAsync();

                balance = scalar == null ? 0 : Convert.ToDecimal(scalar);
            }
            catch (Exception ex)
            {

            }
            return balance;
        }

    }
}
