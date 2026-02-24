using System.ComponentModel.DataAnnotations;

namespace Quizmanagement.Models
{
    public class QuizWiseQuestionsModel
    {
        public int QuizWiseQuestionsID { get; set; }

        public int QuizID { get; set; }

        public int QuestionID { get; set; }


        public int UserID { get; set; }
        public String UserName { get; internal set; }
        public string QuizName { get; internal set; }

        public int TotalQuestions { get; internal set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;

        public DateTime Modified { get; set; } = DateTime.UtcNow;
        public DateTime CreationDate { get; internal set; }
       
        
    }
}
