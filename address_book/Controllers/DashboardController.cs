//using Microsoft.AspNetCore.Mvc;
//using System.Data;
//using System.Data.SqlClient;
//using address_book.Models;

//namespace address_book.Controllers
//{
//    public class DashboardController : Controller
//    {
//        private readonly IConfiguration _configuration;

//        public DashboardController(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        public IActionResult Dashboard()
//        {
//            DashboardModel model = new DashboardModel();
//            string connectionString = _configuration.GetConnectionString("ConnectionString");

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    using (SqlCommand objCmd = new SqlCommand("DashboardCount", conn))
//                    {
//                        objCmd.CommandType = CommandType.StoredProcedure;
//                        using (SqlDataReader objSDR = objCmd.ExecuteReader())
//                        {
//                            if (objSDR.HasRows)
//                            {
//                                DataTable dt = new DataTable();
//                                dt.Load(objSDR);
//                                if (dt.Rows.Count > 0)
//                                {
//                                    model.CityCount = dt.Rows[0]["CityCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["CityCount"]) : 0;
//                                    model.CountryCount = dt.Rows[0]["CountryCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["CountryCount"]) : 0;
//                                    model.StateCount = dt.Rows[0]["StateCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["StateCount"]) : 0;
//                                }
//                                else
//                                {
//                                    ViewBag.ErrorMessage = "No data returned from DashboardCount stored procedure.";
//                                }
//                            }
//                            else
//                            {
//                                ViewBag.ErrorMessage = "Stored procedure returned no rows.";
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                model.CityCount = 0;
//                model.CountryCount = 0;
//                model.StateCount = 0;
//                ViewBag.ErrorMessage = "Error fetching dashboard counts: " + ex.Message;
//            }

//            return View("Index", model);
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using address_book.Models;

namespace address_book.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;

        public DashboardController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Dashboard()
        {
            DashboardModel model = new DashboardModel();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand objCmd = new SqlCommand("DashboardCount", conn))
                    {
                        objCmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader objSDR = objCmd.ExecuteReader())
                        {
                            if (objSDR.HasRows)
                            {
                                DataTable dt = new DataTable();
                                dt.Load(objSDR);
                                if (dt.Rows.Count > 0)
                                {
                                    model.CityCount = dt.Rows[0]["CityCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["CityCount"]) : 0;
                                    model.CountryCount = dt.Rows[0]["CountryCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["CountryCount"]) : 0;
                                    model.StateCount = dt.Rows[0]["StateCount"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["StateCount"]) : 0;
                                }
                                else
                                {
                                    ViewBag.ErrorMessage = "No data returned from DashboardCount stored procedure.";
                                }
                            }
                            else
                            {
                                ViewBag.ErrorMessage = "Stored procedure returned no rows.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                model.CityCount = 0;
                model.CountryCount = 0;
                model.StateCount = 0;
                ViewBag.ErrorMessage = "Error fetching dashboard counts: " + ex.Message;
            }

            return View("Index", model);
        }
    }
}