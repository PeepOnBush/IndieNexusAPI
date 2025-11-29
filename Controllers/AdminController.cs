using System.Security.Claims;
using IndieNexusAPI.Model;
using IndieNexusAPI.Model.HTTP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IndieNexusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IndieNexusDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AdminController(IndieNexusDbContext dbContext, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost("RegisterForAdmin")]
        public async Task<IActionResult> RegisterForAdmin([FromBody] RegistrationModelForAdmin model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (string.IsNullOrEmpty(model.Role))
            {
                return BadRequest(ModelState);
            }

            var roleExist = await _roleManager.FindByNameAsync(model.Role);

            if (roleExist == null)
            {
                return NotFound(new { Message = "không tìm thấy role" });
            }
            //Kiểm tra username đã tồn tại hay chưa
            var userExists = await _userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return Conflict(new { Status = false, Message = "Tên người dùng đã tồn tại" });

            //Tiến hành tạo user mới
            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                DisplayName = model.Username,
                AvatarUrl = "C:\\Users\\USER\\Desktop\\IndieNexus\\Database\\user_avatar\\default.png",
                FacebookUrl = "",
                GithubUrl = ""
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = false, Message = "Mật khẩu phải có trên 6 ký tự, bao gồm: Chữ hoa, chữ thường, số và ký tự đặc biệt" });

            // Assign Role if Provided
            await _userManager.AddToRoleAsync(user, model.Role);

            return Ok(new { Status = true, Message = "Tạo tài khoản thành công" });
        }

        [HttpGet("GetAllUser")]
        public async Task<IActionResult> GetAllUser()
        {
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;

            var userList = await _dbContext.Users.Where(u => u.UserName != userName).Select(u => new
            {
                u.UserName,
                u.Email,
                u.IsBanned,
            }).ToListAsync();

            return Ok(userList);
        }

        [HttpGet("GetAllPendingGames")]
        public async Task<IActionResult> GetAllPendingGames()
        {
            var gameList = await _dbContext.Games.Where(g => g.IsApprove == false).Select(g => new
            {
                g.GameID,
                g.GameName,
                g.UserId,
                g.Developer,
                g.TimeUpload,
            }).ToListAsync();

            return Ok(gameList);
        }

        [HttpGet("GetAllAcceptedGames")]
        public async Task<IActionResult> GetAllAcceptedGames()
        {
            var gameList = await _dbContext.Games.Where(g => g.IsApprove == true).Select(g => new
            {
                g.GameID,
                g.GameName,
                g.Developer,
                g.DateApprove,
            }).ToListAsync();

            return Ok(gameList);
        }

        [HttpPatch("ApproveGame")]
        public IActionResult ApproveGame([FromBody]int gameId)
        {
            Game? game = _dbContext.Games.Where(g => g.GameID == gameId).FirstOrDefault();

            if (game == null)
            {
                return BadRequest(new { Message = "Game không tồn tại" });
            }

            game.IsApprove = true;
            game.DateApprove = DateOnly.FromDateTime(DateTime.Now);

            _dbContext.Games.Update(game);
            _dbContext.SaveChanges();
            return Ok(new { Message = "Approve thành công" });
        }

        [HttpPatch("BanUser")]
        public IActionResult BanUser([FromBody]string userName)
        {
            User? user = _userManager.FindByNameAsync(userName).Result;

            if (user != null)
            {
                user.IsBanned = true;
                _dbContext.Users.Update(user);
                _dbContext.SaveChanges();

                return Ok();
            }

            return BadRequest();
        }

        [HttpPatch("UnBanUser")]
        public IActionResult UnBanUser([FromBody]string userName)
        {
            User? user = _userManager.FindByNameAsync(userName).Result;

            if (user != null)
            {
                user.IsBanned = false;
                _dbContext.Users.Update(user);
                _dbContext.SaveChanges();

                return Ok();
            }

            return BadRequest();
        }

        [HttpDelete("DeleteGame/{gameId}")]
        public async Task<IActionResult> DeleteGame(int gameID)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Không tìm thấy ID game");
            }

            //Kiểm tra id game có tồn tại hay không
            Game? game = await _dbContext.Games.FindAsync(gameID);
            if (game == null)
            {
                return BadRequest("Không tìm thấy ID game");
            }

            //Lấy đường dẫn đến file game
            GameFile? gameFile = await _dbContext.GameFiles.FirstOrDefaultAsync(gameFile => gameFile.GameID == gameID);
            string gamePath = gameFile.FileURL.ToString();

            //Lấy đường dẫn đến icon game
            string gameIcon = game.ImageURL;

            //Tiến hành xóa file game
            if (System.IO.File.Exists(gamePath))
            {
                System.IO.File.Delete(gamePath);
            }

            //Tiến hành xóa Icon game
            if (System.IO.File.Exists(gameIcon))
            {
                System.IO.File.Delete(gameIcon);
            }

            _dbContext.Games.Remove(game);
            _dbContext.SaveChanges();
            return Ok(new { Message = "Xóa game thành công" });
        }

        [HttpGet("GetAllRole")]
        public IActionResult GetAllRole()
        {
            List<string> list = _roleManager.Roles.Select(r => r.Name).ToList();

            return Ok(list);
        }
    }
}
