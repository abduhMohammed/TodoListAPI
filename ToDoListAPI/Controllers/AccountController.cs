using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ToDoListAPI.Models;
using ToDoListAPI.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using ToDoListAPI.Services;

namespace ToDoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public AuthService AuthService { get; }

        public AccountController(AuthService authService)
        {
            AuthService = authService;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO UserFromRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await AuthService.Register(UserFromRequest);

            if(!result.IsAuthenticated)
                return BadRequest(result.Message);
            return Ok(result); 
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO UserFromRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await AuthService.Login(UserFromRequest);

            if(!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [HttpPost("AddRole")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddRole([FromBody] RoleDTO RDTO)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await AuthService.AddRole(RDTO);

            if(result != null)
                return BadRequest(result);

            return Ok(RDTO);
        }

        [HttpGet("Logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await AuthService.LogoutAsync();

            if(result)
                return Ok(new { Message = "Logout Successful" });
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Logout Failed" });
        }
    }
}