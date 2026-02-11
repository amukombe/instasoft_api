namespace PaymentsAPI.Shared.Dtos
{
    public record DashboardKpisDto(
      string TotalVolume,
      int ActiveMerchants,
      int TransactionsToday,
      double TotalVolumeDeltaPct,
      double ActiveMerchantsDeltaPct,
      double TransactionsTodayDeltaPct
  );

    public record ModuleDto(
        string Key,
        string Name,
        string Description
    );
}
