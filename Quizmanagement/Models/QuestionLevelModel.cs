//using System.ComponentModel.DataAnnotations;
//using Microsoft.AspNetCore.Mvc.Rendering;

//namespace Quizmanagement.Models
//{
//    public class QuestionLevelModel
//    {
//        [Required]
//        public int QuestionLevelID { get; set; }
//        [Required]
//        public string QuestionLevel { get; set; }

//        public int UserID { get; set; }
//        public string UserName { get; set; }
//        public DateTime Created { get; set; } = DateTime.UtcNow;

//        public DateTime Modified { get; set; } = DateTime.UtcNow;
//        public DateTime CreationDate { get; internal set; }

//    }
//}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Quizmanagement.Models
{
    public class QuestionLevelModel
    {
        public int QuestionLevelID { get; set; }

        [Required(ErrorMessage = "Question Level is required")]
        public string QuestionLevel { get; set; }

        [Required(ErrorMessage = "User is required")]
        public int UserID { get; set; }

        
        public string UserName { get; set; }

      
        public List<SelectListItem> Users { get; set; }
        public DateTime CreationDate { get; internal set; }
    }
}