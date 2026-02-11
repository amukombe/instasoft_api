using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentsAPI.Interfaces;
using PaymentsAPI.Shared.BusinessLogic;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Dtos;

namespace PaymentsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IConfiguration configuration;

        public UserController(IUserService _userService, IConfiguration _configuration)
        {
            userService = _userService;
            configuration = _configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> CreateUser([FromBody] CreateWalletUserDto dto)
        {
            try
            {

                if (dto == null) return BadRequest("Payload is required.");

                // basic validations
                if (string.IsNullOrWhiteSpace(dto.FullName)) return BadRequest("FullName is required.");
                if (string.IsNullOrWhiteSpace(dto.Email)) return BadRequest("UserEmail is required.");
                if (string.IsNullOrWhiteSpace(dto.PhoneNumber)) return BadRequest("PhoneNumber is required.");
                if (string.IsNullOrWhiteSpace(dto.Password)) return BadRequest("Password is required.");
                if (dto.Password != dto.ConfirmPassword) return BadRequest("Passwords do not match");

                var user = new User
                {
                    FullName = dto.FullName.Trim(),
                    Email = dto.Email.Trim(),
                    PhoneNumber = dto.PhoneNumber?.Trim(),
                    Password = dto.Password.Trim(),
                    CreatedBy = "Test"
                };

                var resp = await userService.SaveSystemUserAsync(user);

                if (resp.Result.Equals("SUCCESS"))
                {
                    return Ok(new { statusCode = "0", status = "SUCCESS", userId = resp.UserId, walletId = resp.WalletId });
                }
                else
                {
                    return Ok(new { statusCode = "9", status = resp.Result, userId = resp.UserId, walletId = resp.WalletId });
                }

               
            }
            catch (Exception ex)
            {
                return Ok(new { statusCode = "9", status = "Error Please contact Adminstrator", userId ="", walletId = "" });
            }
        }

        [HttpPost("Login")]
        public ActionResult<LoginResponse> Login([FromBody] LoginUserDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new LoginResponse { Status = "PAYLOAD_REQUIRED" });
            }
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new LoginResponse {Status = "EMAIL_REQUIRED"});
            }
            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new LoginResponse{ Status = "PASSWORD_REQUIRED"});
            }

            var user = new User
            {
                Email = dto.Email.Trim(),
                Password = dto.Password.Trim()
            };

            var us = userService.GetUserAccess(user);
            if (us == null)
            {
                return Unauthorized(new LoginResponse {Status = "INVALID_CREDENTIALS"});
            }

            if (us.Status != "SUCCESS")
            {
                return Unauthorized(new LoginResponse{Status = us.Status});
            }
            var jwt = new JwtTokenGenerator(configuration);
            var token = jwt.GenerateToken(us);
            var response = new LoginResponse
            {
                UserId = us.UserId,
                Email = us.Email.Trim(),
                FullName = us.FullName,
                UserRoleName = us.UserROleName,
                RoleId = Convert.ToInt32(us.RoleId),
                Status = us.Status,
                Token = token,
            };

            return Ok(response);
        }
    }
}
