using EmployeeTracker.Data;
using EmployeeTracker.Models;
using EmployeeTracker.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context) => _context = context;

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees([FromQuery] string? status)
        //{
        //    var query = _context.Employees
        //        .Include(e => e.EmployeeSkills)
        //            .ThenInclude(es => es.Skill)
        //        .AsQueryable();

        //    if (!string.IsNullOrEmpty(status))
        //        query = query.Where(e => e.Status == status);

        //    return Ok(await query.ToListAsync());
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResultDto>>> GetEmployees(
    [FromQuery] string? status,
    [FromQuery] string? skills, // comma-separated skill names
    [FromQuery] int? employeeId = null)
        {
            var skillList = !string.IsNullOrEmpty(skills)
                ? skills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                : Array.Empty<string>();

            var query = _context.Employees
                .Include(e => e.EmployeeSkills)
                    .ThenInclude(es => es.Skill)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);

            if (employeeId.HasValue)
                query = query.Where(e => e.EmployeeId == employeeId.Value);

            var employees = await query.ToListAsync();

            var results = employees
                .Select(e =>
                {
                    var skillNames = e.EmployeeSkills.Select(es => es.Skill.SkillName).ToList();
                    var matchCount = skillList.Count(s => skillNames.Contains(s, StringComparer.OrdinalIgnoreCase));
                    return new EmployeeResultDto
                    {
                        Employee = e,
                        MatchedSkillCount = matchCount
                    };
                })
                .Where(x => skillList.Length == 0 || x.MatchedSkillCount > 0)
                .OrderByDescending(x => x.MatchedSkillCount)
                .ToList();

            return Ok(results);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeSkills)
                    .ThenInclude(es => es.Skill)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return NotFound();
            return Ok(employee);
        }

        //[HttpGet("by-skill")]
        //public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees(
        //    [FromQuery] string? status,
        //    [FromQuery] string? skillName)
        //{
        //    var query = _context.Employees
        //        .Include(e => e.EmployeeSkills)
        //        .ThenInclude(es => es.Skill)
        //        .AsQueryable();

        //    if (!string.IsNullOrEmpty(status))
        //        query = query.Where(e => e.Status == status);

        //    if (!string.IsNullOrEmpty(skillName))
        //        query = query.Where(e => e.EmployeeSkills.Any(es => es.Skill != null && es.Skill.SkillName == skillName));

        //    return Ok(await query.ToListAsync());

        //}


        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee, [FromQuery] int[]? skillIds)
        {
            if (skillIds != null && skillIds.Length > 0)
            {
                employee.EmployeeSkills = skillIds.Select(id => new EmployeeSkill
                {
                    SkillId = id,
                    Employee = employee
                }).ToList();
            }

            employee.UpdatedOn = DateTime.UtcNow;
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeId }, employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee updatedEmployee, [FromQuery] int[]? skillIds)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeSkills)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return NotFound();

   
            employee.FullName = updatedEmployee.FullName;
            employee.CurrentRole = updatedEmployee.CurrentRole;
            employee.Company = updatedEmployee.Company;
            employee.Education = updatedEmployee.Education;
            employee.Experience = updatedEmployee.Experience;
            employee.LinkedInUrl = updatedEmployee.LinkedInUrl;
            employee.UpdatedOn = DateTime.UtcNow;

            if (skillIds != null)
            {
                
                foreach (var es in employee.EmployeeSkills.ToList())
                {
                    if (!skillIds.Contains(es.SkillId))
                        employee.EmployeeSkills.Remove(es);
                }

                
                foreach (var skillId in skillIds)
                {
                    if (!employee.EmployeeSkills.Any(es => es.SkillId == skillId))
                    {
                        employee.EmployeeSkills.Add(new EmployeeSkill
                        {
                            SkillId = skillId,
                            EmployeeId = employee.EmployeeId
                        });
                    }
                }
            }


            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("resign/{id}")]
        public async Task<IActionResult> ResignEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            if (employee.Status == "Resigned") return BadRequest("Already resigned.");

            employee.Status = "Resigned";
            employee.ResignedOn = DateTime.UtcNow;
            employee.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //[HttpPut("rehire/{id}")]
        //public async Task<IActionResult> RehireEmployee(int id)
        //{
        //    var employee = await _context.Employees.FindAsync(id);
        //    if (employee == null) return NotFound();
        //    if (employee.Status == "Active") return BadRequest("Already active.");

        //    employee.Status = "Active";
        //    employee.ResignedOn = null;
        //    employee.UpdatedOn = DateTime.UtcNow;

        //    await _context.SaveChangesAsync();
        //    return NoContent();
        // }

        [HttpPut("updatefromlinkedin/{id:int}")]
        public async Task<IActionResult> UpdateFromLinkedIn(int id, [FromServices] IEmployeeUpdateService updater, CancellationToken ct)
        {
            var ok = await updater.UpdateFromLinkedInAsync(id, ct);
            if (!ok) return NotFound();
            return NoContent();
        }

    }
}
