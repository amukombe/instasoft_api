using System.Net;
using System.Security.Cryptography.Xml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PaymentsAPI.Shared.BusinessLogic;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Dtos;
using PaymentsAPI.Shared.Mappers;
using PaymentsAPI.Shared.Models;

namespace PaymentsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ProcessPayment processMayment;

        public PaymentsController(ProcessPayment iprocessPayment)
        {
            processMayment = iprocessPayment;
        }
        [Authorize]
        [HttpPost("Withdraw")]
        public async Task<IActionResult> PostT2WAccount([FromBody] MomoDto dto)
        {
            if (dto == null)
                return BadRequest("Payload is required");
            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return BadRequest("Phone number is required");
            var wid = User.FindFirst("walletid")?.Value;
            if (string.IsNullOrWhiteSpace(wid))
                return Unauthorized("Wallet not authenticated");
            try
            {
                var req = MomoMapper.ToProviderRequest(dto);

                TranResponse result = await processMayment.RequestToPay(wid, req.Amount, "EUR", "XX",
                        new Party(dto.PhoneNumber, PartyIdType.Msisdn), "MM", "DD");

                return Ok(new
                {
                    statusCode = result.StatusCode,
                    statusDesc = result.Status,
                    reference = result.TranRef
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    statusCode ="99",
                    statusDesc ="FAILED",
                    reference =""
                });
            }
        }

        [Authorize]
        [HttpPost("Deposit")]
        public async Task<IActionResult> Transfer([FromBody] MomoDto dto)
        {
            if (dto == null)
                return BadRequest("Payload is required");
            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return BadRequest("Phone number is required");
            var wid = User.FindFirst("walletid")?.Value;
            if (string.IsNullOrWhiteSpace(wid))
                return Unauthorized("Wallet not authenticated");
            try
            {
                var req = MomoMapper.ToProviderRequest(dto);

                TranResponse result = await processMayment.Transfer(wid, req.Amount, "EUR", "YY",
                        new Party(dto.PhoneNumber, PartyIdType.Msisdn), "MM", "DD");

                return Ok(new
                {
                    statusCode = result.StatusCode,
                    statusDesc = result.Status,
                    reference = result.TranRef
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    statusCode = "99",
                    statusDesc = "FAILED",
                    reference = ""
                });
            }
          
        }

        [HttpGet("GetCollectionTransactionStatus/{requestid}")]
        public async Task<IActionResult> GetCollectionTransactionStatus([FromRoute] string requestid)
        {
            if (string.IsNullOrWhiteSpace(requestid))
            {
                return BadRequest("requestid is required");
            }

            var transaction = await processMayment.GetCollectionTransactionStatus(requestid);

            return Ok(transaction);
        }

        [HttpGet("GetDisburbsementTransactionStatus/{requestid}")]
        public async Task<IActionResult> GetDisburbsementTransactionStatus([FromRoute] string requestid)
        {
            if (string.IsNullOrWhiteSpace(requestid))
            {
                return BadRequest("requestid is required");
            }

            var transaction = await processMayment.GetDisburbsementTransactionStatus(requestid);

            return Ok(transaction);
        }

        [HttpPost("CreateAPIkey")]
        public async Task<ActionResult<string>> CreateAPIkey(string subscriptionKey)
        {

            if (string.IsNullOrWhiteSpace(subscriptionKey))
                return BadRequest("Subscription key is not configured.");

            // Call existing method
            string apiKey = await processMayment.CreateApiKeyAsync(subscriptionKey);

            // Return apiKey as plain string
            return Ok(apiKey);
        }

        [HttpGet("wallets/{walletId}/balance")]
        public async Task<IActionResult> GetBalance([FromRoute] string walletId)
        {
            if (string.IsNullOrWhiteSpace(walletId)) return BadRequest("walletId required");
            var bal = await processMayment.GetWalletBalance(walletId);
            return Ok(new { walletId, balance = bal });
        }
    }
}
