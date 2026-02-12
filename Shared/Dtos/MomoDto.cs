namespace PaymentsAPI.Shared.Dtos
{
    public sealed class MomoDto
    {
        public decimal Amount { get; init; }
        public string PhoneNumber { get; init; } = default!;
    }
}
