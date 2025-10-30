namespace EmployeeTracker.Models
{
    public class EmployeeResultDto
    {
        public Employee Employee { get; set; } = null!;
        public int MatchedSkillCount { get; set; }
    }
}
