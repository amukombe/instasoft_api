using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentsAPI.Shared.Dtos;

namespace PaymentsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        [HttpGet("kpis")]
        public ActionResult<DashboardKpisDto> GetKpis()
        {
            var dto = new DashboardKpisDto(
                TotalVolume: "UGX 2.4B",
                ActiveMerchants: 1247,
                TransactionsToday: 15432,
                TotalVolumeDeltaPct: 12.5,
                ActiveMerchantsDeltaPct: 8.3,
                TransactionsTodayDeltaPct: 23.1
            );

            return Ok(dto);
        }

        [HttpGet("modules")]
        public ActionResult<IReadOnlyList<ModuleDto>> GetModules()
        {
            IReadOnlyList<ModuleDto> modules = new[]
            {
            new ModuleDto("payments", "Payment Integrations", "MTN, Airtel, banks, Visa, Mastercard, URA with status and volume tracking"),
            new ModuleDto("wallet", "Wallet & Accounts", "Portfolio overview, wallet types, real-time balances, transaction history"),
            new ModuleDto("utilities", "Utility Payments", "Airtime, Electricity, Water, Pay-TV, Internet with quick purchase"),
            new ModuleDto("merchants", "Merchant Management", "Merchant table with onboarding status, volume tracking, industry filters"),
            new ModuleDto("api", "API Portal", "API keys, webhook configuration, endpoint documentation, code examples"),
            new ModuleDto("reports", "Reports & Reconciliation", "Reconciliation status by provider, report templates, custom generator"),
            new ModuleDto("security", "Security & Compliance", "MFA/encryption, audit logs, PCI-DSS, ISO 27001, SOC 2"),
            new ModuleDto("messaging", "Messaging Gateway", "SMS/Email/Push channels, templates, delivery stats"),
            new ModuleDto("settings", "Settings & Modules", "System health, active modules, roadmap: Forex, Card Issuance, Digital Identity")
        };

            return Ok(modules);
        }
    }
}
