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

namespace ToDoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public AccountController
            (UserManager<Application> userManager, SignInManager<Application> signInManager, IConfiguration Configuration)
        {
            UserManager = userManager;
            SignInManager = signInManager;
            this.Configuration = Configuration;
        }

        public UserManager<Application> UserManager { get; }
        public SignInManager<Application> SignInManager { get; }
        public IConfiguration Configuration { get; }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody]RegisterDTO UserFromRequest)
        {
            if (ModelState.IsValid)
            {
                Application User = new Application();
                User.UserName = UserFromRequest.UserName;
                User.Email = UserFromRequest.Email;

                IdentityResult result =
                        await UserManager.CreateAsync(User, UserFromRequest.Password);

                if (result.Succeeded)
                {
                    return Ok();
                }
                foreach(var item in result.Errors)
                {
                    ModelState.AddModelError("Password", item.Description);
                }
            }
            return BadRequest(ModelState);
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO UserFromRequest)
        {
            if (ModelState.IsValid) 
            {
                Application? UserFromDB = 
                    await UserManager.FindByNameAsync(UserFromRequest.UserName);

                if (UserFromDB is not null)
                {
                    bool found =
                        await UserManager.CheckPasswordAsync(UserFromDB, UserFromRequest.Password);

                    if (found)
                    {
                        #region Claims
                        List<Claim> claims = new List<Claim>();

                        claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, UserFromDB.Id.ToString()));
                        claims.Add(new Claim(ClaimTypes.Name, UserFromDB.UserName));

                        var UserRoles = await UserManager.GetRolesAsync(UserFromDB);
                        foreach (var role in UserRoles) 
                        {
                            claims.Add(new Claim(ClaimTypes.Role, role));
                        }
                        #endregion

                        #region Signing_Credentials
                        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["JWT:Secret"]));

                        var SignCred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        #endregion

                        #region Design_The_Token
                        var token = new JwtSecurityToken(
                            issuer: Configuration["JWT:IssuerURL"],
                            audience: Configuration["JWT:AudienceURL"],
                            claims: claims,
                            expires: DateTime.UtcNow.AddHours(1),
                            signingCredentials: SignCred
                            );
                        #endregion

                        return Ok( new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(token),
                            Expiration = DateTime.UtcNow.AddHours(1)
                        }
                        );
                    }
                }
                ModelState.AddModelError("User Name", "User Name OR Password Invalid");
            }
            return BadRequest(ModelState);
        }

        [HttpGet("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await SignInManager.SignOutAsync();

            return Ok(new { Message = "Logout Successful" });
        }
    }
}