//using System.Data.SqlClient;
//using System.Data;
//using Microsoft.AspNetCore.Mvc;
//using Quizmanagement.Models;
//using OfficeOpenXml;

//namespace Quizmanagement.Controllers
//{
//    [CheckAccess]
//    public class MST_QuizController : Controller
//    {
//        private IConfiguration configuration;

//        public MST_QuizController(IConfiguration _configuration)
//        {
//            configuration = _configuration;
//        }

//        public IActionResult MST_QuizForm(int? QuizID)
//        {


//            if (QuizID == null)
//            {
//                var m = new QuizModel
//                {
//                    CreationDate = DateTime.Now
//                };


//                return View(m);
//            }


//            string connectionString = this.configuration.GetConnectionString("ConnectionString");
//            SqlConnection connection = new SqlConnection(connectionString);
//            connection.Open();
//            SqlCommand command = connection.CreateCommand();
//            command.CommandType = CommandType.StoredProcedure;
//            command.CommandText = "PR_Quiz_SelectByPK";
//            command.Parameters.AddWithValue("@QuizID", QuizID);
//            //command.Parameters.AddWithValue("@UserID", 11);
//            command.Parameters.AddWithValue("@UserID", CommonVariables.UserID());

//            SqlDataReader reader = command.ExecuteReader();
//            DataTable table = new DataTable();
//            table.Load(reader);
//            QuizModel model = new QuizModel();

//            foreach (DataRow dataRow in table.Rows)
//            {
//                model.QuizName = dataRow["QuizName"].ToString();
//                model.QuizDate = DateTime.Parse(dataRow["QuizDate"].ToString());

//                model.TotalQuestions = Convert.ToInt32(dataRow["TotalQuestions"]);

//            }
//            return View(model);
//        }


//        public IActionResult MST_QuizList()
//        {
//            string connectionString = this.configuration.GetConnectionString("ConnectionString");
//            SqlConnection connection = new SqlConnection(connectionString);
//            connection.Open();
//            SqlCommand command = connection.CreateCommand();
//            command.CommandType = CommandType.StoredProcedure;
//            command.CommandText = "PR_Quiz_SelectAll";
//            SqlDataReader reader = command.ExecuteReader();
//            DataTable table = new DataTable();
//            table.Load(reader);
//            return View(table);
//        }
//        public IActionResult QuizDelete(int QuizID)
//        {
//            try
//            {
//                string connectionString = configuration.GetConnectionString("ConnectionString");
//                using (SqlConnection connection = new SqlConnection(connectionString))
//                {
//                    connection.Open();
//                    SqlCommand command = connection.CreateCommand();
//                    command.CommandType = CommandType.StoredProcedure;
//                    command.CommandText = "PR_Quiz_Delete";
//                    command.Parameters.Add("@QuizID", SqlDbType.Int).Value = QuizID;


//                    command.ExecuteNonQuery();
//                }

//                TempData["SuccessMessage"] = "Quiz deleted successfully.";
//                return RedirectToAction("MST_QuizList");
//            }
//            catch (Exception ex)
//            {
//                TempData["ErrorMessage"] = "An error occurred while deleting the quiz: " + ex.Message;
//                return RedirectToAction("MST_QuizList");
//            }
//        }
//        [HttpPost]
//        public IActionResult QuizAddEdit(QuizModel model)
//        {

//            if (ModelState.IsValid)
//            {

//                string connectionString = this.configuration.GetConnectionString("ConnectionString");
//                SqlConnection connection = new SqlConnection(connectionString);
//                connection.Open();
//                SqlCommand command = connection.CreateCommand();
//                command.CommandType = CommandType.StoredProcedure;

//                if (model.QuizID == 0)
//                {
//                    command.CommandText = "PR_Quiz_Insert";
//                }
//                else
//                {
//                    command.CommandText = "PR_Quiz_UpdateByPK";
//                    command.Parameters.Add("@QuizID", SqlDbType.Int).Value = model.QuizID;
//                }
//                command.Parameters.Add("@QuizName", SqlDbType.VarChar).Value = model.QuizName;
//                command.Parameters.Add("@TotalQuestions", SqlDbType.VarChar).Value = model.TotalQuestions;
//                command.Parameters.Add("@QuizDate", SqlDbType.DateTime).Value = model.QuizDate;
//                //command.Parameters.Add("@UserID", SqlDbType.Int).Value = 11;
//                command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();

//                command.ExecuteNonQuery();
//                return RedirectToAction("MST_QuizList");
//            }
//            return View("MST_QuizForm", model);
//        }

//        public IActionResult ExportToExcel()
//        {
//            string connectionString = configuration.GetConnectionString("ConnectionString");
//            SqlConnection sqlConnection = new SqlConnection(connectionString);
//            sqlConnection.Open();

//            SqlCommand sqlCommand = sqlConnection.CreateCommand();
//            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
//            sqlCommand.CommandText = "PR_Quiz_SelectAll";
//            sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();

//            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
//            DataTable data = new DataTable();
//            data.Load(sqlDataReader);

//            using (var package = new ExcelPackage())
//            {
//                var worksheet = package.Workbook.Worksheets.Add("DataSheet");

//                worksheet.Cells[1, 1].Value = "QuizName";
//                worksheet.Cells[1, 2].Value = "TotalQuestions";
//                worksheet.Cells[1, 3].Value = "QuizDate";

//                int row = 2;
//                foreach (DataRow item in data.Rows)
//                {
//                    worksheet.Cells[row, 1].Value = item["QuizName"];
//                    worksheet.Cells[row, 2].Value = item["TotalQuestions"];
//                    worksheet.Cells[row, 3].Value = item["QuizDate"];

//                    row++;
//                }

//                var stream = new MemoryStream();
//                package.SaveAs(stream);
//                stream.Position = 0;

//                string excelName = $"Data-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
//                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
//            }
//        }
//    }
//}

using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using Quizmanagement.Models;

namespace Quizmanagement.Controllers
{
    [CheckAccess]
    public class MST_QuizController : Controller
    {
        private readonly IConfiguration configuration;

        public MST_QuizController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        //public IActionResult MST_QuizForm(int? QuizID)
        //{
        //    if (QuizID == null)
        //    {
        //        var model = new QuizModel
        //        {
        //            CreationDate = DateTime.Now
        //        };
        //        return View(model);
        //    }

        //    int? userID = CommonVariables.UserID();
        //    if (userID == null)
        //    {
        //        TempData["ErrorMessage"] = "User not logged in. Please log in to continue.";
        //        return RedirectToAction("MST_UserList", "MST_User");
        //    }

        //    string connectionString = configuration.GetConnectionString("ConnectionString");
        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (SqlCommand command = connection.CreateCommand())
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.CommandText = "PR_Quiz_SelectByPK";
        //            command.Parameters.AddWithValue("@QuizID", QuizID);
        //            command.Parameters.AddWithValue("@UserID", userID);

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                DataTable table = new DataTable();
        //                table.Load(reader);

        //                if (table.Rows.Count == 0)
        //                {
        //                    TempData["ErrorMessage"] = "Quiz not found or you don't have access.";
        //                    return RedirectToAction("MST_QuizList");
        //                }

        //                QuizModel model = new QuizModel();
        //                DataRow dataRow = table.Rows[0];
        //                model.QuizID = Convert.ToInt32(dataRow["QuizID"]);
        //                model.QuizName = dataRow["QuizName"]?.ToString();
        //                model.QuizDate = DateTime.Parse(dataRow["QuizDate"]?.ToString() ?? DateTime.Now.ToString());
        //                model.TotalQuestions = Convert.ToInt32(dataRow["TotalQuestions"] ?? 0);
        //                model.CreationDate = DateTime.Parse(dataRow["Created"]?.ToString() ?? DateTime.Now.ToString());

        //                return View(model);
        //            }
        //        }
        //    }
        //}

        public IActionResult MST_QuizForm(int? QuizID)
        {
            if (QuizID == null)
            {
                var model = new QuizModel
                {
                    CreationDate = DateTime.Now,
                    QuizDate = DateTime.Today // Set a default date for new quizzes
                };
                return View(model);
            }

            int? userID = CommonVariables.UserID();
            if (userID == null)
            {
                TempData["ErrorMessage"] = "User not logged in. Please log in to continue.";
                return RedirectToAction("MST_UserList", "MST_User"); // Adjust to your login action
            }

            string connectionString = configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_Quiz_SelectByPK";
                    command.Parameters.AddWithValue("@QuizID", QuizID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);

                        if (table.Rows.Count == 0)
                        {
                            TempData["ErrorMessage"] = "Quiz not found or you don't have access.";
                            return RedirectToAction("MST_QuizList");
                        }

                        DataRow dataRow = table.Rows[0];
                        QuizModel model = new QuizModel
                        {
                            QuizID = Convert.ToInt32(dataRow["QuizID"]),
                            QuizName = dataRow["QuizName"]?.ToString(),
                            TotalQuestions = Convert.ToInt32(dataRow["TotalQuestions"] ?? 0),
                            QuizDate = dataRow["QuizDate"] != DBNull.Value ? DateTime.Parse(dataRow["QuizDate"].ToString()) : null,
                            UserID = Convert.ToInt32(dataRow["UserID"] ?? 0),
                            CreationDate = DateTime.Parse(dataRow["Created"]?.ToString() ?? DateTime.Now.ToString())
                        };

                        return View(model);
                    }
                }
            }
        }
        public IActionResult MST_QuizList()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_Quiz_SelectAll";
                    command.Parameters.AddWithValue("@UserID", CommonVariables.UserID() ?? 0);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        return View(table);
                    }
                }
            }
        }

        public IActionResult QuizDelete(int QuizID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_Quiz_Delete";
                        command.Parameters.Add("@QuizID", SqlDbType.Int).Value = QuizID;

                        command.ExecuteNonQuery();
                    }
                }

                TempData["SuccessMessage"] = "Quiz deleted successfully.";
                return RedirectToAction("MST_QuizList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while deleting the quiz: {ex.Message}";
                return RedirectToAction("MST_QuizList");
            }
        }

        //[HttpPost]
        //public IActionResult QuizAddEdit(QuizModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        int? userID = CommonVariables.UserID();
        //        if (userID == null)
        //        {
        //            TempData["ErrorMessage"] = "User not logged in. Please log in to continue.";
        //            return RedirectToAction("MST_UserList", "MST_User");
        //        }

        //        if (model.QuizDate == null)
        //        {
        //            ModelState.AddModelError("QuizDate", "Quiz date is required.");
        //            return View("MST_QuizForm", model);
        //        }

        //        string connectionString = configuration.GetConnectionString("ConnectionString");
        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            connection.Open();
        //            using (SqlCommand command = connection.CreateCommand())
        //            {
        //                command.CommandType = CommandType.StoredProcedure;

        //                if (model.QuizID == 0)
        //                {
        //                    command.CommandText = "PR_Quiz_Insert";
        //                }
        //                else
        //                {
        //                    command.CommandText = "PR_Quiz_UpdateByPK";
        //                    command.Parameters.Add("@QuizID", SqlDbType.Int).Value = model.QuizID;
        //                }

        //                command.Parameters.Add("@QuizName", SqlDbType.VarChar).Value = model.QuizName ?? "";
        //                command.Parameters.Add("@TotalQuestions", SqlDbType.Int).Value = model.TotalQuestions;
        //                command.Parameters.Add("@QuizDate", SqlDbType.DateTime).Value = model.QuizDate;
        //                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

        //                try
        //                {
        //                    command.ExecuteNonQuery();
        //                    TempData["SuccessMessage"] = model.QuizID == 0 ? "Quiz added successfully." : "Quiz updated successfully.";
        //                    return RedirectToAction("MST_QuizList");
        //                }
        //                catch (Exception ex)
        //                {
        //                    TempData["ErrorMessage"] = $"Error saving quiz: {ex.Message}";
        //                    return View("MST_QuizForm", model);
        //                }
        //            }
        //        }
        //    }
        //    return View("MST_QuizForm", model);
        //}
        [HttpPost]
        public IActionResult QuizAddEdit(QuizModel model)
        {
            if (ModelState.IsValid)
            {
                int? userID = CommonVariables.UserID();
                if (userID == null)
                {
                    TempData["ErrorMessage"] = "User not logged in. Please log in to continue.";
                    return RedirectToAction("MST_UserList", "MST_User");
                }

                if (model.QuizDate == null)
                {
                    ModelState.AddModelError("QuizDate", "Quiz date is required.");
                    return View("MST_QuizForm", model);
                }

                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        if (model.QuizID == 0)
                        {
                            command.CommandText = "PR_Quiz_Insert";
                        }
                        else
                        {
                            command.CommandText = "PR_Quiz_UpdateByPK";
                            command.Parameters.Add("@QuizID", SqlDbType.Int).Value = model.QuizID;
                        }

                        command.Parameters.Add("@QuizName", SqlDbType.VarChar).Value = model.QuizName ?? "";
                        command.Parameters.Add("@TotalQuestions", SqlDbType.Int).Value = model.TotalQuestions; // Changed to Int
                        command.Parameters.Add("@QuizDate", SqlDbType.DateTime).Value = model.QuizDate;
                        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                        try
                        {
                            command.ExecuteNonQuery();
                            TempData["SuccessMessage"] = model.QuizID == 0 ? "Quiz added successfully." : "Quiz updated successfully.";
                            return RedirectToAction("MST_QuizList");
                        }
                        catch (Exception ex)
                        {
                            TempData["ErrorMessage"] = $"Error saving quiz: {ex.Message}";
                            return View("MST_QuizForm", model);
                        }
                    }
                }
            }
            return View("MST_QuizForm", model);
        }
        public IActionResult ExportToExcel()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.CommandText = "PR_Quiz_SelectAll";
                    sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID() ?? 0;

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        DataTable data = new DataTable();
                        data.Load(sqlDataReader);

                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("QuizData");

                            worksheet.Cells[1, 1].Value = "QuizName";
                            worksheet.Cells[1, 2].Value = "TotalQuestions";
                            worksheet.Cells[1, 3].Value = "QuizDate";

                            int row = 2;
                            foreach (DataRow item in data.Rows)
                            {
                                worksheet.Cells[row, 1].Value = item["QuizName"]?.ToString();
                                worksheet.Cells[row, 2].Value = Convert.ToInt32(item["TotalQuestions"] ?? 0);
                                worksheet.Cells[row, 3].Value = DateTime.Parse(item["QuizDate"]?.ToString() ?? DateTime.Now.ToString());
                                row++;
                            }

                            var stream = new MemoryStream();
                            package.SaveAs(stream);
                            stream.Position = 0;

                            string excelName = $"QuizData-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
                        }
                    }
                }
            }
        }
    }
}
