namespace EmployeeTracker.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string? FullName { get; set; }
        public string? CurrentRole { get; set; }
        public string? Company { get; set; }
        public string? Education { get; set; }
        public int Experience { get; set; }
       // public string? Skills { get; set; }
        public string? LinkedInUrl { get; set; }
        public DateTime UpdatedOn { get; set; }
        public String Status { get; set; } = "Active";
        public DateTime? ResignedOn { get; set; }

        public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
    }
}
 