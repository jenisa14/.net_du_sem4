using Microsoft.AspNetCore.Mvc;
using Quizmanagement.Models;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;

namespace Quizmanagement.Controllers
{
    public class MST_UserController : Controller
    {
        private readonly IConfiguration _configuration;

        public MST_UserController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

    
        [HttpPost]
        public IActionResult MST_UserForm(UserModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("connectionString")))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("PR_User_ValidateLogin", conn); 
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserName", model.UserName);
                        cmd.Parameters.AddWithValue("@Password", model.Password); 
                        cmd.Parameters.AddWithValue("@Email", model.EmailID);
                        cmd.ExecuteNonQuery();
                        return RedirectToAction("MST_UserList"); 
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                    return View(model);
                }
            }
            return View(model);
        }

        
        public IActionResult MST_UserList()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult Login(UserModel model)
        {
            //if (ModelState.IsValid)
            //{
                try
                {
                    using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("PR_User_ValidateLogin", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserName", model.UserName);
                        cmd.Parameters.AddWithValue("@Password", model.Password);

                        SqlDataReader reader = cmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow dr = dt.Rows[0];

                            // Storing session data
                            HttpContext.Session.SetString("UserID", dr["UserID"].ToString());
                            HttpContext.Session.SetString("UserName", dr["UserName"].ToString());
                            HttpContext.Session.SetString("Email", dr["Email"].ToString());

                            // Redirect to Home/Index
                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Invalid User Name or Password";
                            return RedirectToAction("MST_UserList");
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                    return RedirectToAction("MST_UserList");
                }
            //}

            //return View("MST_UserList", model);
            return View();
        }


        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("MST_UserList");
        }
    }
}