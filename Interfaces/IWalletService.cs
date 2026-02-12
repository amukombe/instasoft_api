namespace PaymentsAPI.Interfaces
{
    public interface IWalletService
    {
        Task<decimal> GetWalletBalanceAsync(string walletId);
    }
}
