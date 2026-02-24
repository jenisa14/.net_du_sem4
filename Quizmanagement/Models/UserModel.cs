using System.ComponentModel.DataAnnotations;

namespace Quizmanagement.Models
{
    public class UserModel
    {
        public int UserID { get; set; }

        [Required]
        public string UserName { get; set; }

        public string EmailID { get; set; }

        [Required]
        public string Password { get; set; }

      
    }
}



