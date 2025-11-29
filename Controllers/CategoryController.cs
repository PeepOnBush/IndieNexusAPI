using IndieNexusAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace IndieNexusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IndieNexusDbContext _dbContext;
        public CategoryController(IndieNexusDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("GetAllCategories")]
        public IActionResult GetAllCategories()
        {
            var list = _dbContext.Categorys.Select(ca => new
            {
                ca.CategoryId,
                ca.CategoryName
            }).ToList();
            return Ok(list);
        }
    }
}
