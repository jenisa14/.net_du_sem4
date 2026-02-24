using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Quizmanagement.Models;
using System.Reflection;
using OfficeOpenXml;

namespace Quizmanagement.Controllers
{
    public class MST_QuestionController : Controller
    {
        private readonly IConfiguration configuration;

        public MST_QuestionController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult MST_QuestionForm(int? QuestionID)
        {


            if (QuestionID == null)
            {
                QuestionLevelDropDown();
                return View(new QuestionModel { CreationDate = DateTime.Now });
            }

            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                QuestionLevelDropDown();


                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_Question_SelectByPK";
                        command.Parameters.AddWithValue("@QuestionID", QuestionID);
                        //command.Parameters.AddWithValue("@UserID", 11);
                        command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return View(new QuestionModel
                                {
                                    QuestionText = reader["QuestionText"].ToString(),
                                    QuestionLevelID = Convert.ToInt32(reader["QuestionLevelID"]),
                                    OptionA = reader["OptionA"].ToString(),
                                    OptionB = reader["OptionB"].ToString(),
                                    OptionC = reader["OptionC"].ToString(),
                                    OptionD = reader["OptionD"].ToString(),
                                    CorrectOption = reader["CorrectOption"].ToString()[0], 
                                    QuestionMarks = Convert.ToInt32(reader["QuestionMarks"]),
                                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error fetching question: " + ex.Message;
            }

            return RedirectToAction("MST_QuestionList");

        }

        public IActionResult MST_QuestionList()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_Question_SelectAll";
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
            }

            return View(table);
        }


        public IActionResult QuestionDelete(int? QuestionID)
        {
            if (QuestionID == null)
            {
                TempData["ErrorMessage"] = "Invalid Question ID.";
                return RedirectToAction("MST_QuestionList");
            }

            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_Question_Delete", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@QuestionID", QuestionID);

                        //command.Parameters.AddWithValue("@UserID", 11);

                        command.ExecuteNonQuery();
                    }
                }

                TempData["SuccessMessage"] = "Question deleted successfully.";
            }
            catch (Exception ex)
            {
              
                TempData["ErrorMessage"] = "An error occurred while deleting the question.";
            }

            return RedirectToAction("MST_QuestionList");
        }


        [HttpPost]
        public IActionResult QuestionAddEdit(QuestionModel model)
        {
            if (ModelState.IsValid)
            {
                if (!IsValidQuestionLevelID(model.QuestionLevelID))
                {
                    ModelState.AddModelError("QuestionLevelID", "Invalid Question Level ID. Please select a valid level.");
                    return View("MST_QuestionForm", model);
                }

                try
                {
                    string connectionString = configuration.GetConnectionString("ConnectionString");
                    QuestionLevelDropDown();


                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = connection.CreateCommand())
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            if (model.QuestionID == 0)
                            {
                                command.CommandText = "PR_Question_Insert";
                            }
                            else
                            {
                                command.CommandText = "PR_Question_UpdateByPK";
                                command.Parameters.AddWithValue("@QuestionID", model.QuestionID);
                            }

                            command.Parameters.AddWithValue("@QuestionText", model.QuestionText);
                            command.Parameters.AddWithValue("@QuestionLevelID", model.QuestionLevelID);
                            command.Parameters.AddWithValue("@OptionA", model.OptionA);
                            command.Parameters.AddWithValue("@OptionB", model.OptionB);
                            command.Parameters.AddWithValue("@OptionC", model.OptionC);
                            command.Parameters.AddWithValue("@OptionD", model.OptionD);

                            command.Parameters.AddWithValue("@CorrectOption", model.CorrectOption);
                            command.Parameters.AddWithValue("@QuestionMarks", model.QuestionMarks);
                            command.Parameters.AddWithValue("@IsActive", model.IsActive);
                            //command.Parameters.AddWithValue("@UserID", 13);
                            command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();


                            Console.WriteLine("Executing Insert with QuestionLevelID: " + model.QuestionLevelID);
                            Console.WriteLine("Executing SQL Command: " + command.CommandText);


                            try
                            {
                                command.ExecuteNonQuery();
                                Console.WriteLine("Insert Executed Successfully!");
                            }
                            catch (SqlException ex)
                            {
                                Console.WriteLine("SQL Error: " + ex.Message);
                                TempData["ErrorMessage"] = "SQL Error: " + ex.Message;
                                return View("MST_QuestionForm", model);
                            }
                        }
                    }

                    TempData["SuccessMessage"] = "Question saved successfully.";
                    return RedirectToAction("MST_QuestionList");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("C# Exception: " + ex.Message);
                    TempData["ErrorMessage"] = "An error occurred while saving the question: " + ex.Message;
                }
            }
            return View("MST_QuestionForm", model);
        }

        private bool IsValidQuestionLevelID(int questionLevelID)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT COUNT(*) FROM QuestionLevel WHERE QuestionLevelID = @QuestionLevelID";
                    command.Parameters.AddWithValue("@QuestionLevelID", questionLevelID);

                    int count = (int)command.ExecuteScalar();

                    using (SqlCommand checkExistingIDs = new SqlCommand("SELECT QuestionLevelID FROM QuestionLevel", connection))
                    using (SqlDataReader reader = checkExistingIDs.ExecuteReader())
                    {
                        Console.WriteLine($"Checking QuestionLevelID in DB: {questionLevelID}, Found Count: {count}");
                        Console.Write("Existing IDs in DB: ");
                        while (reader.Read())
                        {
                            Console.Write(reader["QuestionLevelID"] + " ");
                        }
                        Console.WriteLine();
                    }

                    return count > 0;
                }
            }
        }

        public IActionResult ExportToExcel()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = "PR_Question_SelectAll";
            sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            DataTable data = new DataTable();
            data.Load(sqlDataReader);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DataSheet");

               
                worksheet.Cells[1, 1].Value = "QuestionText";
                worksheet.Cells[1, 2].Value = "QuestionLevel";
                worksheet.Cells[1, 3].Value = "OptionA";
                worksheet.Cells[1, 4].Value = "OptionB";
                worksheet.Cells[1, 5].Value = "OptionC";
                worksheet.Cells[1, 6].Value = "OptionD";
                worksheet.Cells[1, 7].Value = "CorrectOption";
                worksheet.Cells[1, 8].Value = "QuestionMarks";
                worksheet.Cells[1, 9].Value = "IsActive";


                int row = 2;
                foreach (DataRow item in data.Rows)
                {
                    worksheet.Cells[row, 1].Value = item["QuestionText"];
                    worksheet.Cells[row, 2].Value = item["QuestionLevel"];
                    worksheet.Cells[row, 3].Value = item["OptionA"];
                    worksheet.Cells[row, 4].Value = item["OptionB"];
                    worksheet.Cells[row, 5].Value = item["OptionC"];
                    worksheet.Cells[row, 6].Value = item["OptionD"];
                    worksheet.Cells[row, 7].Value = item["CorrectOption"];
                    worksheet.Cells[row, 8].Value = item["QuestionMarks"];
                    worksheet.Cells[row, 9].Value = item["IsActive"];

                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"Data-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        public void QuestionLevelDropDown()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_QuestionLevel_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();
            SqlDataReader reader2 = command2.ExecuteReader();//error 
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuestionLevelDropDownModel> questionlevelList = new List<QuestionLevelDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuestionLevelDropDownModel model = new QuestionLevelDropDownModel();
                model.QuestionLevelID = Convert.ToInt32(data["QuestionLevelID"]);
                model.QuestionLevel = data["QuestionLevel"].ToString();
                questionlevelList.Add(model);
            }
            ViewBag.QuestionlevelList = questionlevelList;
        }



    }
}



