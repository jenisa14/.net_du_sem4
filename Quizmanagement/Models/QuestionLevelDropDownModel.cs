using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Quizmanagement.Models
{
    public class QuestionLevelDropDownModel
    {
        public int QuestionLevelID { get; set; }
        public string QuestionLevel { get; set; }

        //public List<SelectListItem> UserList { get; set; }



        //public List<SelectListItem> QuestionLevelList { get; set; }
    }
}
