using EmployeeTracker.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SkillsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("names")]
        public async Task<ActionResult<IEnumerable<string>>> GetSkillNames()
        {
            var skillNames = await _context.Skills
                .Select(s => s.SkillName)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();
            return Ok(skillNames);
        }
    }
}
