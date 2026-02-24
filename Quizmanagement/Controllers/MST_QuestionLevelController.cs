using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Quizmanagement.Models;
using OfficeOpenXml;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;

namespace Quizmanagement.Controllers
{
    public class MST_QuestionLevelController : Controller
    {
        private IConfiguration configuration;


        public MST_QuestionLevelController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }


        public IActionResult MST_QuestionLevelForm(int? QuestionLevelID)
        {
            if (QuestionLevelID == null)
            {
                var m = new QuestionLevelModel
                {
                    CreationDate = DateTime.Now
                };
                return View(m);
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuestionLevel_SelectByPK";
                    command.Parameters.AddWithValue("@QuestionLevelID", QuestionLevelID);
                    //command.Parameters.AddWithValue("@UserID", 13);
                    command.Parameters.AddWithValue("@UserID", CommonVariables.UserID());

                    SqlDataReader reader = command.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);

                    QuestionLevelModel model = new QuestionLevelModel();
                    
                    foreach (DataRow dataRow in table.Rows)
                    {
                        model.QuestionLevel = dataRow["QuestionLevel"].ToString();
                        model.UserName = dataRow["UserName"].ToString(); 
                    }
                    return View(model);
                }
            }
        }

        public IActionResult MST_QuestionLevelList()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuestionLevel_SelectAll";
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }
        public IActionResult QuestionLevelDelete(int QuestionLevelID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuestionLevel_DeleteByPK";
                    command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = QuestionLevelID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "QuestionLevel deleted successfully.";
                return RedirectToAction("MST_QuestionLevelList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the Questionlevel: " + ex.Message;
                return RedirectToAction("MST_QuestionLevelList");
            }
        }
       
        [HttpPost]
        public IActionResult QuestionLevelAddEdit(QuestionLevelModel model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (model.QuestionLevelID == 0)
                {
                    command.CommandText = "PR_QuestionLevel_Insert";
                }
                else
                {
                    command.CommandText = "PR_QuestionLevel_UpdateByPK";
                    command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = model.QuestionLevelID;
                }

                command.Parameters.AddWithValue("@QuestionLevel", model.QuestionLevel);
                command.Parameters.AddWithValue("@UserName", model.UserName);
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();


                command.ExecuteNonQuery();
                return RedirectToAction("MST_QuestionLevelList");
            }

            return View("MST_QuestionLevelForm", model);
        }

        
        public IActionResult ExportToExcel()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = "PR_QuestionLevel_SelectAll";
            sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariables.UserID();


            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            DataTable data = new DataTable();
            data.Load(sqlDataReader);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DataSheet");

                // Add headers
                worksheet.Cells[1, 1].Value = "QuestionLevel";
                worksheet.Cells[1, 2].Value = "UserName";

                // Add data
                int row = 2;
                foreach (DataRow item in data.Rows)
                {
                    worksheet.Cells[row, 1].Value = item["QuestionLevel"];
                    worksheet.Cells[row, 2].Value = item["UserName"];
                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"Data-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

     


    }
}

