using Auto.Ecom.Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auto.Ecom.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AutoDbContext _context;
        public CategoryController(AutoDbContext context)
        {
            _context = context;
        }
        [HttpGet ("GetAllCategories")]
        public IActionResult GetCategories()
        {
            var categories = _context.CategoryMasters.ToList();
            return Ok(categories);
        }

    }
}
