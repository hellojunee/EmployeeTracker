namespace EmployeeTracker.Models
{
    public class Skill
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = null!;
        public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();

    }
}
