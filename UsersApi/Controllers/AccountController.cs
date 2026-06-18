using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UsersApi.Models;

namespace UsersApi.Controllers
{
    [ApiController]
    public class AccountController:ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signinManager;
        private readonly IConfiguration _config;
        public AccountController(UserManager<User> userManager,SignInManager<User> signinManager , 
            IConfiguration config) {
    
            _userManager = userManager;
            _config = config;
            _signinManager = signinManager;
        }


        [Authorize]
        [HttpPost]
        [Route("api/Demo")]
        public IActionResult Demo() {

            return Ok("success");
        }

        [HttpPost]
            [Route("api/Register")]
        public async Task<IActionResult> Register([FromBody]RegisterDTO registerDTO)
        {
             var result=await _userManager.CreateAsync(new User { UserName = registerDTO.UserName, Email = registerDTO.Email }, registerDTO.Password);
            if(result.Succeeded)
                return Ok("User registered successfully");
            return BadRequest(result.Errors);
        }

        [HttpPost]
        [Route("api/Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var user = await _userManager.FindByNameAsync(loginDTO.UserName);
            if (user != null)
                if (await _userManager.CheckPasswordAsync(user, loginDTO.Password))
                {
                    var stringtoken = GetJwtToken(user);
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true,   // Prevents JavaScript access
                        Secure = true,     // Ensures cookie is sent over HTTPS only
                        SameSite = SameSiteMode.Strict, // Mitigates CSRF attacks
                        Expires = DateTime.UtcNow.AddHours(1)
                    };

                    Response.Cookies.Append("jwtToken", stringtoken , cookieOptions);

                    return Ok(new
                    {
                        token=stringtoken,
                        Message = "User logged in successfully"
                    });
                }
                else
                    return BadRequest("Invalid password");
            return BadRequest("User doesnt exist");
        }


        [HttpPost]
        [Route("api/Logout")]
        public IActionResult Logout(User user)
        {
            Response.Cookies.Delete("jwtToken");
          //  await _signinManager.SignOutAsync(user);
            return Ok("User logged out successfully");
        }

        [NonAction]
        public string GetJwtToken(User user)
        {
            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
              };

            var jwtToken = new JwtSecurityToken(
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddDays(30),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])
                        ),
                    SecurityAlgorithms.HmacSha256Signature)
                );
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }

        [HttpDelete]
        [Route("api/DeleteUser")]
        public async Task<IActionResult> DeleteUser(string UserName)
        {
            var user= await _userManager.FindByNameAsync(UserName);
            if(user is not null)
            {
                var result=await _userManager.DeleteAsync(user);
                return Ok("User removed succsesfully");
            }
            return NotFound("User {UserName} doesnt exist");
        }

        [HttpPost]
        [Route("api/ModifyUser")]
        public async Task<IActionResult> ModifyUser(RegisterDTO registerDTO)
        {
            var user = await _userManager.FindByNameAsync(registerDTO.UserName);
            if (user is not null) {
                user.PasswordHash = registerDTO.Password;
                user.Email = registerDTO.Email;
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    return Ok("User modified successfully");
                }
                else
                {
                    return Content("Not able to modify");
                }
            }
            return NotFound("User doesnt exist");
        }

        [HttpGet]
        [Route("api/GetUserByName")]
        public async Task<User> GetUserByName(string UserName)
        {
            var user = await _userManager.FindByNameAsync(UserName);
            return user;
        }

        [HttpGet]
        [Route("api/GetUsers")]
        public List<User> GetUsers()
        {
            var userslist =  _userManager.Users.ToList();
            return userslist;
        }



    }
}
