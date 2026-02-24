namespace Quizmanagement.Models
{
    public class QuizModel
    {
        public int QuizID { get; set; }
        public string? QuizName { get; set; } // Made nullable to avoid warning
        public int TotalQuestions { get; set; }
        public DateTime? QuizDate { get; set; }
        public int UserID { get; set; }
        public DateTime CreationDate { get; set; }
    }
}