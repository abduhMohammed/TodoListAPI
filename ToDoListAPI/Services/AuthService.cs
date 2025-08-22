using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ToDoListAPI.DTO;
using ToDoListAPI.Models;

namespace ToDoListAPI.Services
{
    public class AuthService
    {
        public AuthService
            (UserManager<Application> userManager, RoleManager<IdentityRole> roleManager, SignInManager<Application> signInManager, IConfiguration Configuration)
        {
            UserManager = userManager;
            RoleManager = roleManager;
            SignInManager = signInManager;
            this.Configuration = Configuration;
        }

        public UserManager<Application> UserManager { get; }
        public RoleManager<IdentityRole> RoleManager { get; }
        public SignInManager<Application> SignInManager { get; }
        public IConfiguration Configuration { get; }

        public async Task<AuthDTO> Register(RegisterDTO UserFromRequest)
        {
            var ExistingUser = await UserManager.FindByNameAsync(UserFromRequest.UserName);
            var ExistingEmail = await UserManager.FindByEmailAsync(UserFromRequest.Email);

            if (ExistingUser != null || ExistingEmail != null)
                return new AuthDTO { Message = "User or Email Already registerd" };

            Application User = new Application
            {
                UserName = UserFromRequest.UserName,
                Email = UserFromRequest.Email
            };

            IdentityResult result = await UserManager.CreateAsync(User, UserFromRequest.Password);
            if (!result.Succeeded)
            {
                var errors = string.Empty;
                foreach (var item in result.Errors)
                {
                    errors += item.Description + " ";
                }
            }

            await UserManager.AddToRoleAsync(User, "User");

            return new AuthDTO
            {
                Message = "User Created Successfully",
                IsAuthenticated = true,
                Username = User.UserName,
                Email = User.Email,
                Roles = new List<string> { "User" }
            };
        }

        public async Task<AuthDTO> Login(LoginDTO UserFromRequest)
        {
            var user = await UserManager.FindByNameAsync(UserFromRequest.UserName);
            bool found = await UserManager.CheckPasswordAsync(user, UserFromRequest.Password);

            if (user == null || found == false)
                return new AuthDTO { Message = "UserName or Password is incorrect" };

            #region Claims
            List<Claim> claims = new List<Claim>();

                    claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
                    claims.Add(new Claim(ClaimTypes.Name, user.UserName));

                    var UserRoles = await UserManager.GetRolesAsync(user);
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

            return new AuthDTO
            {
                Username = user.UserName,
                Email = user.Email,
                IsAuthenticated = true,
                Roles = UserRoles.ToList(),
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresOn = DateTime.UtcNow.AddHours(1)
            };
        }

        public async Task<string> AddRole(RoleDTO RDto)
        {
            var User = await UserManager.FindByIdAsync(RDto.UserID);
            var Role = await RoleManager.FindByNameAsync(RDto.RoleName);

            if (User == null || Role == null)
                return "User or Role Not Found";

            bool found = await UserManager.IsInRoleAsync(User, RDto.RoleName);
            if (found)
                return "User Already Assigned to this Role";

            IdentityResult result = await UserManager.AddToRoleAsync(User, RDto.RoleName);

            return (!result.Succeeded) ? string.Empty : "Something went wrong";
        }

        public async Task<bool> LogoutAsync()
        {
            try
            {
                await SignInManager.SignOutAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}