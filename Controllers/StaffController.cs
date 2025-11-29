using System.Security.Claims;
using IndieNexusAPI.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IndieNexusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StaffController : ControllerBase
    {
        private readonly IndieNexusDbContext _dbContext;
        private readonly UserManager<User> _userManager;

        public StaffController(IndieNexusDbContext dbContext, UserManager<User> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        [HttpDelete("DeleteComment")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest(new { Message = "Không tìm thấy unique_name" });
            }

            var user = await _userManager.FindByNameAsync(userName);

            Review? comment = _dbContext.Reviews.Find(id);

            if (comment == null)
            {
                return NotFound();
            }

            if(role.ToUpper() == "USER" && comment.UserId != user.Id)
            {
                 return Forbid();
            }

            _dbContext.Reviews.Remove(comment);
            _dbContext.SaveChanges();

            return Ok();
        }
    }
}
