using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IndieNexusAPI.Model;
using IndieNexusAPI.Model.HTTP;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace IndieNexusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthenticateController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            //Kiểm tra username đã tồn tại hay chưa
            var userExists = await _userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return Conflict( new { Status = false, Message = "Tên người dùng đã tồn tại" });

            //Tiến hành tạo user mới
            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                DisplayName = model.Username,
                AvatarUrl = "C:\\Users\\USER\\Desktop\\IndieNexus\\Database\\user_avatar\\default.png",
                FacebookUrl = "",
                GithubUrl = "",
                IsBanned = false,
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = false, Message = "Mật khẩu phải có trên 6 ký tự, bao gồm: Chữ hoa, chữ thường, số và ký tự đặc biệt" });

            //Mặc định khi người dùng đăng ký sẽ có role là User
            await _userManager.AddToRoleAsync(user, "User");

            return Ok(new { Status = true, Message = "Tạo tài khoản thành công" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            //Kiểm tra Username có tồn tại hay không
            var user = await _userManager.FindByNameAsync(model.Username);

            if(user == null)
            {
                user = await _userManager.FindByEmailAsync(model.Username);
            }

            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return Unauthorized(new { Status = false, Message = "Tên tài khoản hoặc mật khẩu không đúng" });

            if (user.IsBanned == true)
            {
                return Forbid();
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var token = GenerateToken(authClaims);
            return Ok(new { Status = true, Message = "Đăng nhập thành công", Token = token });
        }


        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var jwtSettings = _configuration.GetSection("JWTKey");
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(Convert.ToDouble(jwtSettings["TokenExpiryTimeInDay"])),
                Issuer = jwtSettings["ValidIssuer"],
                Audience = jwtSettings["ValidAudience"],
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

    }
}
