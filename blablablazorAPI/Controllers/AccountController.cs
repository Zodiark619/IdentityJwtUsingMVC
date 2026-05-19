using blablazorBusiness.Services.IServices;
using blablazorModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blablablazorAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountServices _accountServices;

        public AccountController(IAccountServices accountServices)
        {
            _accountServices = accountServices;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest authRequest)
        {

            var result=await _accountServices.Login(authRequest);
            return Ok(result);

        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest authRequest)
        {

            var result=await _accountServices.Register(authRequest);
            return Ok(result);

        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout( )
        {

            var result=await _accountServices.Logout();
            return Ok(result);

        }
    }
}
