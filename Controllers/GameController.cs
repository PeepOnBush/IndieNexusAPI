using System.Diagnostics;
using System.Security.Claims;
using IndieNexusAPI.Model;
using IndieNexusAPI.Model.HTTP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;

namespace IndieNexusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class GameController : ControllerBase
    {
        //Đường dẫn tới thư mục lưu file
        private readonly string storePath = "C:\\Users\\USER\\Desktop\\IndieNexus\\Database";
        
        private readonly UserManager<User> _userManager;
        private readonly IndieNexusDbContext _dbContext;
        public GameController(UserManager<User> userManager, IndieNexusDbContext dbContext) 
        {
            _userManager = userManager;
            _dbContext = dbContext;

            if (Directory.Exists(storePath) == false)
            {
                Directory.CreateDirectory(storePath);
            }
        }

        private async Task<string> SaveGameInfo(GameUploadModel game, string filePath, string imagePath, string userId)
        {
            try
            {
                //Tạo đối tượng và lưu thông tin vào bảng Games
                Game gameDb = new Game
                {
                    UserId = userId,
                    GameName = game.GameName,
                    Developer = game.Developer ?? "",
                    Description = game.Description ?? "",
                    Version = game.GameVersion ?? "",
                    ImageURL = imagePath ?? "",
                    TimeUpload = DateTime.Now,
                };
                await _dbContext.Games.AddAsync(gameDb);
                await _dbContext.SaveChangesAsync();
                //Tạo đối tượng và lưu thông tin vào bảng GameFile
                int length = (int)game.GameFile.Length;
                GameFile gameFile = new GameFile
                {
                    GameID = gameDb.GameID,
                    FileURL = filePath,
                    FileSize = length,
                };
                await _dbContext.GameFiles.AddAsync(gameFile);

                //Tạo đối tượng và lưu thông tin vào bảng CategoryDetal
                CategoryDetal detal = new CategoryDetal();
                foreach(string cate in game.Category)
                {
                    detal.GameId = gameDb.GameID;
                    detal.GameName = gameDb.GameName;
                    detal.CategoryId = _dbContext.Categorys.Where(c => c.CategoryName == cate).Select(c => c.CategoryId).FirstOrDefault();

                    await _dbContext.CategoryDetals.AddAsync(detal);
                    await _dbContext.SaveChangesAsync();
                }
                
            }
            catch (Exception ex)
            {
                return "Không thể thêm vào cơ sở dữ liệu. Lỗi: " + ex.Message;
            }

            return "";
        }

        [HttpPost("UploadGame")]
        [Authorize]
        [RequestSizeLimit(1024L * 1024 * 1024)]
        public async Task<IActionResult> UploadGame([FromForm]GameUploadModel game)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            //Kiểm tra tính hợp lệ của file game
            if (game.GameFile == null || game.GameFile.Length == 0)
            {
                return BadRequest("File không hợp lệ");
            }

            //Kiểm tra UserID có tồn tại trong cơ sở dữ liệu chưa
            string? userName = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return Unauthorized(new { Message = "Token không hợp lệ" });
            }
            User? userExists = await _userManager.FindByNameAsync(userName);
            if (userExists == null)
            {
                return Unauthorized(new { Message = "Không tìm thấy user" });
            }

            //Tạo đường dẫn lưu file và icon
            string fileExtention = game.GameFile.FileName.Substring(game.GameFile.FileName.LastIndexOf("."));
            string timeF = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filePath = Path.Combine(storePath + "\\game_file", timeF + "_" + game.GameName + fileExtention);

            string iconExtention = game.Image.FileName.Substring(game.Image.FileName.LastIndexOf("."));
            string timeI = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string iconPath = Path.Combine(storePath + "\\icon_file", timeI + "_" + game.GameName + iconExtention);


            //Tiến hành lưu file và icon vào thư mục
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                await game.GameFile.CopyToAsync(stream);
            }
            using (FileStream stream = new FileStream(iconPath, FileMode.Create))
            {
                await game.Image.CopyToAsync(stream);
            }

            //Tiến hành lưu thông tin của game vào cơ sở dữ liệu
            string savedResults = await SaveGameInfo(game, filePath, iconPath, userExists.Id);
            if (savedResults != "")
            {
                return StatusCode(500, savedResults);
            }

            //Thông báo hoàn thành
            return Ok(new { Message = "Tải lên thành công", FileName = filePath});
        }

        [HttpGet("DownloadFileGame")]
        [Authorize]
        public async Task<IActionResult> DownloadFileGame([FromQuery] int gameID)
        {
            //Kiểm tra id game có tồn tại hay không
            Game? game = await _dbContext.Games.FindAsync(gameID);
            if (game == null)
            {
                return NotFound(new {Message = "Không tìm thấy ID game" });
            }
            
            //Tìm đường dẫn đến thư mục chứa file game bằng GameID
            GameFile? gameFile = await _dbContext.GameFiles.FirstOrDefaultAsync(gameFile => gameFile.GameID == gameID);
            string gamePath = gameFile.FileURL.ToString();
            if (!System.IO.File.Exists(gamePath))
            {
                return NotFound(new { Message = "\"Lỗi không tìm thấy file game trên máy chủ\"" });
            }

            //Lưu thông tin lượt tải về vào bảng download
            string? userName = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return Unauthorized(new { Message = "Token không hợp lệ" });
            }
            User? user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return Unauthorized(new { Message = "Không tìm thấy user" });
            }

            Download? downloadExits = _dbContext.Downloads.Where(d => d.GameID == gameID && d.UserId == user.Id).FirstOrDefault();
            if(downloadExits == null)
            {
                Download download = new Download
                {
                    GameID = gameID,
                    UserId = user.Id,
                    DownloadTime = DateTime.Now
                };
                _dbContext.Downloads.Add(download);
                _dbContext.SaveChanges();
            }


            //Đọc file game và lưu vào biến stream
            FileStream stream = new FileStream(gamePath, FileMode.Open, FileAccess.Read);

            //Đọc phần mở rộng của file(định dạng .rar hoặc .zip)
            string fileExtention = gamePath.Substring(gamePath.LastIndexOf("."));

            //Đặt tên cho file khi người dùng tải về (Tên game + phần mở rộng)
            string fileName = game.GameName + fileExtention;

            //Cấu hình loại file mà API sẽ trả về
            string fileType = "application/octet-stream";

            //Trả về file game, loại file, tên file
            return File(stream, fileType, fileName);
        }

        [HttpGet("GetAllGame")]
        public async Task<IActionResult> GetAllGame()
        {
            try
            {
                var games = await _dbContext.Games
                    .Where(g => g.IsApprove == true)
                    .Select(g => new
                    {
                        g.GameID,
                        g.GameName,
                        g.DateApprove,

                        // Đếm số lượt tải cho từng game
                        DownloadsCount = _dbContext.Downloads.Count(d => d.GameID == g.GameID),

                        // Lấy danh sách tên thể loại cho từng game
                        Categories = _dbContext.CategoryDetals
                            .Where(cd => cd.GameId == g.GameID)
                            .Join(_dbContext.Categorys,
                                  cd => cd.CategoryId,
                                  c => c.CategoryId,
                                  (cd, c) => c.CategoryName)
                            .ToList()
                    })
                    .ToListAsync();

                return Ok(games);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi khi lấy dữ liệu từ server");
            }
        }


        [HttpGet("GetGameInfo")]
        public async Task<IActionResult> GetGameInfo([FromQuery]int gameID)
        {
            Game? game = await _dbContext.Games.FindAsync(gameID);
            if (game == null)
            {
                return NotFound(new { Message = "Không tìm thấy ID game" });
            }

            int gameSize = await _dbContext.GameFiles.Where(g => g.GameID == gameID).Select(g => g.FileSize).FirstOrDefaultAsync();
            int downloadsCount = await _dbContext.Downloads.Where(g => g.GameID == gameID).CountAsync();
            List<string> categories= new List<string>();

            List<int> categoriesID = await _dbContext.CategoryDetals
                .Where(ca => ca.GameId == gameID)
                .Select(ca => ca.CategoryId)
                .ToListAsync();

            foreach(int item in categoriesID)
            {
                string? categoryName = _dbContext.Categorys
                    .Where(ca => ca.CategoryId == item)
                    .Select(ca => ca.CategoryName)
                    .FirstOrDefault();

                categories.Add(categoryName);
            }

            var gameInfo = await _dbContext.Games.Where(g => g.GameID == gameID).Select(g => new
            {
                g.GameID,
                g.GameName,
                g.Version,
                g.Description,
                g.Developer,
                g.DateApprove,
                g.UserId,
                GameSize = gameSize,
                DownloadsCount = downloadsCount,
                Categories = categories
            }).FirstOrDefaultAsync();

            return Ok(gameInfo);
        }

        [HttpGet("GetGameIcon")]
        public async Task<IActionResult> GetGameIcon(int gameID)
        {
            //Kiểm tra game có tồn tại hay không
            Game? game = await _dbContext.Games.FindAsync(gameID);
            if (game == null)
            {
                return NotFound(new {Message = "Không tìm thấy ID game" });
            }

            //lấy đường dẫn tới icon game và kiểm tra icon có tồn tại hay không
            string gameIconPath = game.ImageURL;
            if (!System.IO.File.Exists(gameIconPath))
            {
                return NotFound(new { Message = "Không tìm thấy Icon game" });
            }

            FileStream stream = new FileStream(gameIconPath, FileMode.Open, FileAccess.Read);

            string fileExtension = Path.GetExtension(gameIconPath).Trim();

            string fileType = GetMimeType(fileExtension);
            string fileName = $"{game.GameName}_Icon{fileExtension}";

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


        [HttpGet("SearchGame")]
        public async Task<IActionResult> SearchGame([FromQuery]string type, string searchString)
        {
            try
            {
                if (string.IsNullOrEmpty(searchString))
                {
                    return BadRequest("searchString không được để trống.");
                }

                List<dynamic> searchList;

                switch (type)
                {
                    case "GameName":
                        searchList = await (
                            from game in _dbContext.Games
                            where game.GameName.ToLower().Contains(searchString.ToLower()) && game.IsApprove == true
                            join detail in _dbContext.CategoryDetals on game.GameID equals detail.GameId
                            join category in _dbContext.Categorys on detail.CategoryId equals category.CategoryId
                            group category by new { game.GameID, game.GameName, game.DateApprove } into gameGroup
                            select new
                            {
                                gameGroup.Key.GameID,
                                gameGroup.Key.GameName,
                                gameGroup.Key.DateApprove,
                                Categories = gameGroup.Select(c => c.CategoryName).ToList()
                            }
                        ).ToListAsync<dynamic>();
                        break;

                    case "Category":
                        var gameIds = await (
                                from game in _dbContext.Games
                                join detail in _dbContext.CategoryDetals on game.GameID equals detail.GameId
                                join category in _dbContext.Categorys on detail.CategoryId equals category.CategoryId
                                where category.CategoryName.ToLower().Contains(searchString.ToLower()) && game.IsApprove == true
                                select game.GameID
                            ).Distinct().ToListAsync();

                        searchList = await (
                            from game in _dbContext.Games
                            where gameIds.Contains(game.GameID)
                            join detail in _dbContext.CategoryDetals on game.GameID equals detail.GameId
                            join category in _dbContext.Categorys on detail.CategoryId equals category.CategoryId
                            group category by new { game.GameID, game.GameName, game.DateApprove } into gameGroup
                            select new
                            {
                                gameGroup.Key.GameID,
                                gameGroup.Key.GameName,
                                gameGroup.Key.DateApprove,
                                Categories = gameGroup.Select(c => c.CategoryName).ToList()
                            }
                        ).ToListAsync<dynamic>();

                        break;

                    default:
                        searchList = await (
                            from game in _dbContext.Games
                            join detail in _dbContext.CategoryDetals on game.GameID equals detail.GameId
                            join category in _dbContext.Categorys on detail.CategoryId equals category.CategoryId
                            group category by new { game.GameID, game.GameName, game.DateApprove } into gameGroup
                            select new
                            {
                                gameGroup.Key.GameID,
                                gameGroup.Key.GameName,
                                gameGroup.Key.DateApprove,
                                Categories = gameGroup.Select(c => c.CategoryName).ToList()
                            }
                        ).ToListAsync<dynamic>();
                        break;
                }


                return Ok(searchList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi server: " + ex.Message);
            }
        }

        [HttpPost("PostComment")]
        [Authorize]
        public async Task<IActionResult> PostComment(PostCommentModel post)
        {
            //Debug.WriteLine(post.Comment);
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

            Review review = new Review
            {
                GameID = post.GameId,
                UserId = user.Id,
                Comment = post.Comment,
                CommentTime = DateTime.Now,
            };

            _dbContext.Reviews.Add(review);
            _dbContext.SaveChanges();

            return Ok(review);
        }

        [HttpGet("GetAllComment")]
        public IActionResult GetAllComment(int GameId)
        {
            var comments = _dbContext.Reviews
                .Where(r => r.GameID == GameId)
                .Select(r => new
                {
                    r.ID,
                    r.GameID,
                    r.UserId,
                    r.Comment,
                    r.CommentTime,
                    DisplayName = _dbContext.Users
                        .Where(u => u.Id == r.UserId)
                        .Select(u => u.DisplayName)
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(comments);
        }


        [HttpGet("GetFeaturedGame")]
        public IActionResult GetFeaturedGame()
        {
            var gameId = _dbContext.Downloads.GroupBy(g => g.GameID)
                .Select(g => new {
                    GameID = g.Key,
                    DownloadCount = g.Count()
                })
                .OrderByDescending(g => g.DownloadCount)
                .FirstOrDefault();

            if (gameId == null)
            {
                return Ok();
            }
            var game = _dbContext.Games
                .Where(g => g.GameID == gameId.GameID)
                .Select (g => new { 
                    g.GameID,
                    g.GameName,
                    DownloadCount = gameId.DownloadCount
                }).FirstOrDefault();

            return Ok(game);
        }

        //[HttpPost("UpdateGame")]
        //public async Task<IActionResult> UpdateGame()
        //{

        //}
    }
}