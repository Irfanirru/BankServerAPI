using BankServer.DTOS;
using BankServer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BankServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("singup")]
        public IActionResult Singup(SingupDTO dTO)
        {
            _userService.CreateUser(dTO);
            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDTO dTO)
        {
            _userService.loginUser(dTO);
            return Ok();
        }
    }
}
