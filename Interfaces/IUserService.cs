using PaymentsAPI.Shared.Classes;

namespace PaymentsAPI.Interfaces
{
    public interface IUserService
    {
        Task<(string Result, string UserId, string WalletId)> SaveSystemUserAsync(User user);
        int ResetUser(User user);
        User GetUserAccess(User user);
    }
}
