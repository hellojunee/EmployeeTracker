using EmployeeTracker.Data;
using EmployeeTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeTracker.Service
{
    public class EmployeeUpdateService : IEmployeeUpdateService
    {
        private readonly AppDbContext _db;
        private readonly HttpClient _http;
        private readonly IConfiguration _cfg;

        public EmployeeUpdateService(AppDbContext db, IHttpClientFactory hf, IConfiguration cfg)
        {
            _db = db;
            _http = hf.CreateClient("updates");
            _cfg = cfg;
        }
        public async Task<bool> UpdateFromLinkedInAsync(int employeeId, CancellationToken ct = default)
        {
            var emp = await _db.Employees
                .Include(e => e.EmployeeSkills).ThenInclude(es => es.Skill)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId, ct);

            if (emp == null) return false;

            var webhook = _cfg["Updates:WebhookUrl"];
            if (string.IsNullOrWhiteSpace(webhook))
                throw new InvalidOperationException("Updates:WebhookUrl is not configured.");

            // Fix: Define the payload object before using it
            var payload = new
            {
                employeeId = emp.EmployeeId,
                linkedInUrl = emp.LinkedInUrl
            };

            using var resp = await _http.PostAsJsonAsync(webhook, payload, ct);
            resp.EnsureSuccessStatusCode();

            var li = await resp.Content.ReadFromJsonAsync<LinkedInData>(cancellationToken: ct);
            if (li == null) return false;

            if (emp.Status == "Active")
            {
                emp.Education = li.Education ?? emp.Education;
                if (li.Experience.HasValue && li.Experience.Value > emp.Experience) emp.Experience = li.Experience.Value;
                MergeSkills(emp, li.Skills);
            }
            else
            {
                emp.FullName = li.FullName ?? emp.FullName;
                emp.CurrentRole = li.CurrentRole ?? emp.CurrentRole;
                emp.Company = li.Company ?? emp.Company;
                emp.Education = li.Education ?? emp.Education;
                if (li.Experience.HasValue) emp.Experience = li.Experience.Value;
                MergeSkills(emp, li.Skills);
            }
            emp.UpdatedOn = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return true;
        }
        private static void MergeSkills(Employee emp, IEnumerable<string>? newSkills)
        {
            if (newSkills == null) return;
            var existing = emp.EmployeeSkills.Select(es => es.Skill.SkillName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var s in newSkills.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (existing.Contains(s)) continue;

                emp.EmployeeSkills.Add(new EmployeeSkill
                {
                    Skill = new Skill { SkillName = s },
                    EmployeeId = emp.EmployeeId
                });

            }
        }
        private sealed class LinkedInData
        {
            public string? FullName { get; set; }
            public string? CurrentRole { get; set; }
            public string? Company { get; set; }
            public string? Education { get; set; }
            public int? Experience { get; set; }
            public List<string>? Skills { get; set; }
        }

    }
}

