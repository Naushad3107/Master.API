using Masters.Application.Interface;
using Masters.Domain.DTOs.LoginDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Master.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {


        IAuth auth;
        IConfiguration config;

        public AuthController(IAuth auth, IConfiguration config)
        {
            this.auth = auth;
            this.config = config;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Auth(LoginDTO login)
        {
            if (login == null)
            {
                return BadRequest("Please Enter Credentials");
            }
            var token = await auth.Login(login.Email, login.Password);


            if (string.IsNullOrEmpty(token) || token.Contains("Invalid"))
            {
                return Unauthorized(new { message = "Invalid credentials." });
            }
            return Ok(new
            {
                token
            });
        }

    }
}
