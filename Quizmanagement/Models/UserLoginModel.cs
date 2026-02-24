using System.ComponentModel.DataAnnotations;

namespace Quizmanagement.Models
{
    public class UserLoginModel
    {
        
        public required string UserName { get; set; }
       
        public required string Password { get; set; }
    }
}
