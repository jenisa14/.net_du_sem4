using System.ComponentModel.DataAnnotations;

namespace Employee.Models
{
    public class EmployeeModel
    {
        [Required]
        public int? EmpId { get; set; }

        [Required]

        public string EmpName { get; set; }

        [Required]

        public string EmpSalary { get; set; }

        [Required]
        public string EmpDepartment { get; set; }

        [Required]

        public int EmpJoiningDate { get; set; }
    }
}
