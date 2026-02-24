using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using address_book.Models;

namespace address_book.Controllers
{
    public class CountryController : Controller
    {
        private readonly IConfiguration _configuration;

        #region configuration
        public CountryController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        #endregion

        #region CountryList
        public IActionResult CountryList()
        {
            string connectionstr = this._configuration.GetConnectionString("ConnectionString");

            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(connectionstr);
            conn.Open();


            SqlCommand objCmd = conn.CreateCommand();
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.CommandText = "PR_LOC_Country_SelectAll";

            SqlDataReader objSDR = objCmd.ExecuteReader();
            dt.Load(objSDR);
            conn.Close();
            return View("CountryList", dt);
        }
        #endregion

        #region Delete
        public IActionResult CountryDelete(int CountryID)
        {
            string connectionstr = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection conn = new SqlConnection(connectionstr))
            {
                conn.Open();
                using (SqlCommand sqlCommand = conn.CreateCommand())
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.CommandText = "PR_LOC_Country_Delete";
                    sqlCommand.Parameters.AddWithValue("@CountryID", CountryID);
                    sqlCommand.ExecuteNonQuery();
                }
            }
            return RedirectToAction("CountryList");
        }
        #endregion


        #region Add
        // This action displays the City Add/Edit form
        public IActionResult CountryAddEdit(int? CountryID)
        {
            // Load the dropdown list of countries
            //LoadCountryList();

            // Check if an edit operation is requested
            if (CountryID.HasValue)
            {
                string connectionstr = _configuration.GetConnectionString("ConnectionString");
                DataTable dt = new DataTable();

                // Fetch country details by ID
                using (SqlConnection conn = new SqlConnection(connectionstr))
                {
                    conn.Open();
                    using (SqlCommand objCmd = conn.CreateCommand())
                    {
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.CommandText = "PR_LOC_Country_SelectByPK";
                        objCmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = CountryID;

                        using (SqlDataReader objSDR = objCmd.ExecuteReader())
                        {
                            dt.Load(objSDR); // Load data into DataTable
                        }
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    // Map data to CountryModel
                    CountryModel model = new CountryModel();
                    foreach (DataRow dr in dt.Rows)
                    {
                        model.CountryID = Convert.ToInt32(dr["CountryID"]);
                        model.CountryName = dr["CountryName"].ToString();
                       
                        model.CountryCode = dr["CountryCode"].ToString();
                        //ViewBag.StateList = GetStateByCountryID(model.CountryID); // Load states for selected country
                    }
                    //GetStatesByCountry(model.CountryID);
                    return View("CountryAddEdit", model); // Return populated model to view
                }
            }

            return View("CountryAddEdit"); // For adding a new city
        }

        #endregion

        #region Save
        // Save action handles both insert and update operations
        [HttpPost]
        public IActionResult Save(CountryModel modelCountry)
        {
            if (ModelState.IsValid)
            {
                string connectionstr = _configuration.GetConnectionString("ConnectionString");
                using (SqlConnection conn = new SqlConnection(connectionstr))
                {
                    conn.Open();
                    using (SqlCommand objCmd = conn.CreateCommand())
                    {
                        objCmd.CommandType = CommandType.StoredProcedure;

                        // Choose procedure based on operation (insert or update)
                        if (modelCountry.CountryID == null)
                        {
                            objCmd.CommandText = "PR_LOC_Country_Insert";
                        }
                        else
                        {
                            objCmd.CommandText = "PR_LOC_Country_Update";
                            objCmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = modelCountry.CountryID;
                        }

                        // Pass parameters
                        objCmd.Parameters.Add("@CountryName", SqlDbType.VarChar).Value = modelCountry.CountryName;
                        objCmd.Parameters.Add("@CountryCode", SqlDbType.VarChar).Value = modelCountry.CountryCode;
                  

                        objCmd.ExecuteNonQuery(); 
                    }
                }

                TempData["CountryInsertMsg"] = "Record Saved Successfully"; 
                return RedirectToAction("CountryList");
               

            }

            return View("CountryAddEdit", modelCountry);
        }
        #endregion


    }
}
