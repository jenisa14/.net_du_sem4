using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Quizmanagement.Models;

namespace Quizmanagement.Controllers
{
    [CheckAccess] // Restrict access to authenticated users
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;

        public DashboardController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            DashboardModel model = new DashboardModel();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DashboardCount", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows && reader.Read())
                            {
                                model.QuizCount = reader["QuizCount"] != DBNull.Value ? Convert.ToInt32(reader["QuizCount"]) : 0;
                                model.QuestionCount = reader["QuestionCount"] != DBNull.Value ? Convert.ToInt32(reader["QuestionCount"]) : 0;
                                model.QuestionLevelCount = reader["QuestionLevelCount"] != DBNull.Value ? Convert.ToInt32(reader["QuestionLevelCount"]) : 0;
                                model.QuizWiseQuestionsCount = reader["QuizWiseQuestionsCount"] != DBNull.Value ? Convert.ToInt32(reader["QuizWiseQuestionsCount"]) : 0;
                            }
                            else
                            {
                                ViewBag.ErrorMessage = "No data returned from DashboardCount stored procedure.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                model.QuizCount = 0;
                model.QuestionCount = 0;
                model.QuestionLevelCount = 0;
                model.QuizWiseQuestionsCount = 0;
                ViewBag.ErrorMessage = $"Error fetching dashboard counts: {ex.Message}";
            }

            return View(model);
        }
    }
}