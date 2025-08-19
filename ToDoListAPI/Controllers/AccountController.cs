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
        public AccountController(UserManager<Application> userManager, IConfiguration Configuration)
        {
            UserManager = userManager;
            this.Configuration = Configuration;
        }

        public UserManager<Application> UserManager { get; }
        public IConfiguration Configuration { get; }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO UserFromRequest)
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
                Application UserFromDB = 
                    await UserManager.FindByNameAsync(UserFromRequest.UserName);

                if(UserFromDB != null)
                {
                    bool found =
                        await UserManager.CheckPasswordAsync(UserFromDB, UserFromRequest.Password);

                    if (found)
                    {
                        #region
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

                        #region
                        string sekretKey = "this is my secret key, i'm abduh mohamed abduh abdelaziz";
                        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(sekretKey));

                        var SignCred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        #endregion

                        #region
                        var token = new JwtSecurityToken(
                            issuer: Configuration["JWT:IssuerURL"],
                            audience: Configuration["JWT:AudienceURL"],
                            claims: claims,
                            expires: DateTime.UtcNow.AddHours(1),
                            signingCredentials: SignCred
                            );
                        #endregion

                        //var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                        //return Ok(tokenString);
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

        [Authorize]
        [HttpPost("Change-Password")]
        public async Task<IActionResult> ChangePassword([FromBody]ChangePasswordDTO changePasswordDTO)
        {
            if (ModelState.IsValid) 
            {
                var user = await UserManager.GetUserAsync(User);
                if (user != null)
                {
                    IdentityResult result =
                            await UserManager
                                .ChangePasswordAsync(user, changePasswordDTO.OldPassword, changePasswordDTO.NewPassword);

                    if (result.Succeeded)
                    {
                        return Ok("Password Changed Successfully!");
                    }
                    return BadRequest(result.Errors.ToList());
                }
            }
            return BadRequest(ModelState.ToList());
        }
    }
}