using System;
using System.ComponentModel.DataAnnotations;

namespace Quizmanagement.Models
{
    public class QuestionModel
    {
        public int QuestionID { get; set; }

        [Required(ErrorMessage = "Question text is required.")]
        public string QuestionText { get; set; }

        
        public int QuestionLevelID { get; set; }

        [Required(ErrorMessage = "Option A is required.")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Option B is required.")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Option C is required.")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Option D is required.")]
        public string OptionD { get; set; }

    
        public char CorrectOption { get; set; }

      
        public int QuestionMarks { get; set; }

        public bool IsActive { get; set; } = true;
        [Required]
        public int UserID { get; set; }

        //public string UserName { get; set; }
        public DateTime Modified { get; set; } = DateTime.UtcNow;

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }


    //public class QuestionModel
    //    {
    //        public int QuestionID { get; set; }
    //        public string QuestionText { get; set; }
    //        public int QuestionLevelID { get; set; }
    //        public string OptionA { get; set; }
    //        public string OptionB { get; set; }
    //        public string OptionC { get; set; }
    //        public string OptionD { get; set; }
    //        public char CorrectOption { get; set; }
    //        public int QuestionMarks { get; set; }
    //        public bool IsActive { get; set; }
    //        public int UserID { get; set; } // For dropdown binding (who created this question)
    //        public DateTime CreationDate { get; set; }
    //    }
    }

