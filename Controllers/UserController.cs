using System.Dynamic;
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
    [Authorize]
    public class UserController : Controller
    {
        private readonly string storePath = "C:\\Users\\USER\\Desktop\\IndieNexus\\Database";
        private readonly IndieNexusDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        public UserController(IndieNexusDbContext dbContext, UserManager<User> userManager) 
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        [HttpGet("GetUserInfo")]
        [Authorize]
        public async Task<IActionResult> GetUserInfo()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest(new {Message = "Không tìm thấy unique_name" });
            }

            User? user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return BadRequest(new { Message = "Không tìm thấy User" });
            }

            var UserInfo = _dbContext.Users.Where(u  => u.UserName == userName).Select(u => new
            {
                u.Id,
                u.DisplayName,
                u.Email,
                u.PhoneNumber,
                u.DateOfBirth,
                u.FacebookUrl,
                u.GithubUrl
            }).FirstOrDefault();

            return Ok(UserInfo);
        }

        [HttpGet("GetUserAvatar")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserAvatar(string id)
        {
            User? user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return BadRequest(new { Message = "Không tìm thấy User" });
            }

            //lấy đường dẫn tới icon game và kiểm tra icon có tồn tại hay không
            string avatarUrl = user.AvatarUrl;
            if (!System.IO.File.Exists(avatarUrl))
            {
                return NotFound(new { Message = "Không tìm thấy avatar" });
            }

            FileStream stream = new FileStream(avatarUrl, FileMode.Open, FileAccess.Read);

            string fileExtension = Path.GetExtension(avatarUrl).Trim();

            string fileType = GetMimeType(fileExtension);
            string fileName = $"{user}_avatar{fileExtension}";

            return File(stream, fileType, fileName);
        }

        private string GetMimeType(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

        [HttpPatch("UpdateUserInfo")]
        [Authorize]
        public async Task<IActionResult> UpdateUserInfo(UserInfoModel info)
        {
            //kiểm tra thông tin user trong token
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest(new { Message = "Không tìm thấy unique_name" });
            }
            User? user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return BadRequest(new { Message = "Không tìm thấy User" });
            }

            try
            {
                if (info.Avatar != null && info.Avatar.Length != 0)
                {
                    string avatarName = user.UserName + "_avatar." + info.Avatar.FileName.Substring(info.Avatar.FileName.LastIndexOf("."));
                    string avatarPath = Path.Combine(storePath + "\\user_avatar", avatarName);

                    using (FileStream stream = new FileStream(avatarPath, FileMode.Create))
                    {
                        await info.Avatar.CopyToAsync(stream);
                    }
                    user.AvatarUrl = avatarPath;
                }

                if (!string.IsNullOrEmpty(info.DisplayName))
                {
                    user.DisplayName = info.DisplayName;
                }

                if (info.DayOfBirth != null)
                {
                    user.DateOfBirth = info.DayOfBirth!;
                }

                if (info.FacebookUrl != null)
                {
                    user.FacebookUrl = info.FacebookUrl;
                }

                if (info.GithubUrl != null)
                {
                    user.GithubUrl = info.GithubUrl;
                }

                if (!string.IsNullOrEmpty(info.PhoneNumber))
                {
                    var result = await _userManager.SetPhoneNumberAsync(user, info.PhoneNumber);
                    if (!result.Succeeded)
                    {
                        return BadRequest(result.Errors);
                    }
                }

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    return BadRequest(updateResult.Errors);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {Message = "Lỗi: " + ex.Message});
            }

            return Ok(new {Message = "Đã cập nhật thành công"});
        }

        [HttpGet("GetUploadGames")]
        public async Task<IActionResult> GetUploadGames()
        {
            //kiểm tra thông tin user trong token
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.FindFirst(ClaimTypes.Name)?.Value;

            User? user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return BadRequest(new { Message = "Không tìm thấy User" });
            }

            try
            {
                var gameInfo = await _dbContext.Games.Where(g => g.UserId == user.Id).Select(g => new
                {
                    g.GameID,
                    g.GameName,
                    g.Version,
                    g.Description,
                    g.Developer,
                    g.TimeUpload,
                    g.DateApprove,
                    g.UserId,
                }).ToListAsync();

                if (gameInfo == null)
                {
                    return BadRequest();
                }

                return Ok(gameInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetDownloadGames")]
        public async Task<IActionResult> GetDownloadGames()
        {
            //kiểm tra thông tin user trong token
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.FindFirst(ClaimTypes.Name)?.Value;

            User? user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return BadRequest(new { Message = "Không tìm thấy User" });
            }

            try
            {
                var downloadedGames = await _dbContext.Downloads
                    .Where(d => d.UserId == user.Id)
                    .Join(_dbContext.Games,
                          d => d.GameID,
                          g => g.GameID,
                          (d, g) => new
                          {
                              g.GameID,
                              g.GameName,
                              g.Version,
                              g.Description,
                              g.Developer,
                              g.DateApprove,
                              g.UserId,
                              d.DownloadTime // thời gian tải xuống
                          })
                    .ToListAsync();


                if (downloadedGames == null)
                {
                    return BadRequest();
                }

                return Ok(downloadedGames);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
