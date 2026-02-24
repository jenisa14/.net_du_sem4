using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Quizmanagement.Models;
using OfficeOpenXml;

namespace Quizmanagement.Controllers
{
    public class MST_QuizWiseQuestionsController : Controller
    {
        private IConfiguration configuration;

        public MST_QuizWiseQuestionsController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult MST_QuizWiseQuestionsForm(int? QuizWiseQuestionsID)
        {
            QuizDropDown();
            QuestionDropDown();

            if (QuizWiseQuestionsID == null)
            {
                var m = new QuizWiseQuestionsModel
                {
                    CreationDate = DateTime.Now,
                   
                };
                return View(m);
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_QuizWiseQuestions_SelectByPK";
                command.Parameters.AddWithValue("@QuizWiseQuestionsID", QuizWiseQuestionsID);
                //command.Parameters.AddWithValue("@UserID", 11);-


                command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();
                SqlDataReader reader = command.ExecuteReader();
                
                DataTable table = new DataTable();
                table.Load(reader);

                QuizWiseQuestionsModel model = new QuizWiseQuestionsModel();
                
                foreach (DataRow dataRow in table.Rows)
                {
                  
                    model.QuizName = dataRow["QuizName"].ToString();

                    model.TotalQuestions = Convert.ToInt32(dataRow["TotalQuestions"]);
                    model.UserName = dataRow["UserName"].ToString();
                }
                return View(model);
            }
        }
        public IActionResult MST_QuizWiseQuestionsList()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuizWiseQuestions_SelectAll";
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }
        public IActionResult QuizWiseQuestionsDelete(int QuizWiseQuestionsID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuizWiseQuestions_Delete";
                    command.Parameters.Add("@QuizWiseQuestionsID", SqlDbType.Int).Value = QuizWiseQuestionsID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "Quiz deleted successfully.";
                return RedirectToAction("MST_QuizWiseQuesionsList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the quiz: " + ex.Message;
                return RedirectToAction("MST_QuizWiseQuesionsList");
            }
        }
        [HttpPost]

        public IActionResult QuizWiseQuestionsAddEdit(QuizWiseQuestionsModel model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                QuizDropDown();
                QuestionDropDown();



                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (model.QuizWiseQuestionsID == 0)
                {
                    command.CommandText = "PR_QuizWiseQuestions_Insert";
                }
                else
                {
                    command.CommandText = "PR_QuizWiseQuestions_UpdateByPK";
                    command.Parameters.Add("@QuizWiseQuestionsID", SqlDbType.Int).Value = model.QuizWiseQuestionsID;
                }
                command.Parameters.Add("@QuizName",SqlDbType.VarChar).Value = model.QuizName;
                command.Parameters.Add("@TotalQuestions", SqlDbType.Int).Value = model.TotalQuestions;
                command.Parameters.Add("@UserName", SqlDbType.VarChar).Value = model.UserName;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();
                //command.Parameters.AddWithValue("@UserID", 11);

                command.ExecuteNonQuery();
                return RedirectToAction("MST_QuizWiseQuestionsList");
            }

            return View("MST_QuizWiseQuestionsForm", model);
        }

        public IActionResult ExportToExcel()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = "PR_QuizWiseQuestions_SelectAll";
            sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();


            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            DataTable data = new DataTable();
            data.Load(sqlDataReader);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DataSheet");

                // Add headers
                //worksheet.Cells[1, 1].Value = "QuestionText";
                //worksheet.Cells[1, 2].Value = "OptionA";
                //worksheet.Cells[1, 3].Value = "OptionB";
                //worksheet.Cells[1, 4].Value = "OptionC";
                //worksheet.Cells[1, 5].Value = "OptionD";
                //worksheet.Cells[1, 6].Value = "CorrectOption";
                //worksheet.Cells[1, 7].Value = "QuestionMarks";
                worksheet.Cells[1, 1].Value = "QuizName";
                worksheet.Cells[1, 2].Value = "TotalQuestions";
                worksheet.Cells[1, 3].Value = "UserName";

                // Add data
                int row = 2;
                foreach (DataRow item in data.Rows)
                {
                    worksheet.Cells[row, 1].Value = item["QuizName"];
                    worksheet.Cells[row, 2].Value = item["TotalQuestions"];
                    worksheet.Cells[row, 3].Value = item["UserName"];
                    //worksheet.Cells[row, 1].Value = item["QuestionText"];
                    //worksheet.Cells[row, 2].Value = item["OptionA"];
                    //worksheet.Cells[row, 3].Value = item["OptionB"];
                    //worksheet.Cells[row, 4].Value = item["OptionC"];
                    //worksheet.Cells[row, 5].Value = item["OptionD"];
                    //worksheet.Cells[row, 6].Value = item["CorrectOption"];
                    //worksheet.Cells[row, 7].Value = item["QuestionMarks"];

                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"Data-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
        public void QuizDropDown()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_Quiz_SelectForDropDown";
            //command2.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuizDropDownModel> quizList = new List<QuizDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuizDropDownModel model = new QuizDropDownModel();
                model.QuizID = Convert.ToInt32(data["QuizID"]);
                model.QuizName = data["QuizName"].ToString();
                quizList.Add(model);
            }
            ViewBag.QuizList = quizList;
        }

        public void QuestionDropDown()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_Question_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuestionDropDownModel> questionList = new List<QuestionDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuestionDropDownModel model = new QuestionDropDownModel();
                model.QuestionID = Convert.ToInt32(data["QuestionID"]);
                model.QuestionText = data["QuestionText"].ToString();
                questionList.Add(model);
            }
            ViewBag.QuestionList = questionList;
        }

        

    }
}


