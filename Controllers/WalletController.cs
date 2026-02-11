using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentsAPI.Shared.BusinessLogic;

namespace PaymentsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        private readonly ProcessPayment processMayment;
        public WalletController(ProcessPayment iprocessPayment)
        {
            processMayment = iprocessPayment;
        }

        [HttpGet("{walletId}/balance")]
        public async Task<IActionResult> GetBalance([FromRoute] string walletId)
        {
            if (string.IsNullOrWhiteSpace(walletId)) return BadRequest("walletId required");
            try
            {
                var bal = await processMayment.GetWalletBalance(walletId);
                return Ok(new { walletId, balance = bal });
            }
            catch (Exception ex)
            {
                return Ok(new { walletId, balance = 0 });
            }
        }
    }
}
