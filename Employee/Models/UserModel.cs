using System.ComponentModel.DataAnnotations;

namespace Employee.Models
{
    public class UserModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]

        public int Password { get; set; }
    }
}
