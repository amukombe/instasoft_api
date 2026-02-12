namespace PaymentsAPI.Shared.Dtos
{
    public class LoginResponse
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string UserRoleName { get; set; } = null!;
        public int RoleId { get; set; }
        public string Status { get; set; } = null!;
        public string Token { get; set; }
    }
}
