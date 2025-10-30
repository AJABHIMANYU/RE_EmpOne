using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ragempthree.Domain.Entities
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int DeptId { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();
    }
}