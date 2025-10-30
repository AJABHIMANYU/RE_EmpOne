using System.ComponentModel.DataAnnotations;

namespace ragempthree.Domain.Entities
{
    public class EmployeeProject
    {
        [Key]
        public int EmpId { get; set; }
        [Key]
        public int ProjectId { get; set; }

        public virtual Employee Employee { get; set; }
        public virtual Project Project { get; set; }
    }
}