using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using address_book.Models;

namespace address_book.Controllers
{
    public class StateController : Controller
    {
        private readonly IConfiguration _configuration;

        #region configuration
        public StateController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        #endregion

        #region StateList
        public IActionResult StateList()
        {
            string connectionstr = this._configuration.GetConnectionString("ConnectionString");

            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(connectionstr);
            conn.Open();


            SqlCommand objCmd = conn.CreateCommand();
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.CommandText = "PR_LOC_State_SelectAll";

            SqlDataReader objSDR = objCmd.ExecuteReader();
            dt.Load(objSDR);
            conn.Close();
            return View("StateList", dt);
        }
        #endregion
        #region Delete
        public IActionResult StateDelete(int SateID)
        {
            string connectionstr = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection conn = new SqlConnection(connectionstr))
            {
                conn.Open();
                using (SqlCommand sqlCommand = conn.CreateCommand())
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.CommandText = "PR_LOC_State_Delete";
                    sqlCommand.Parameters.AddWithValue("@StateID", SateID);
                    
                    sqlCommand.ExecuteNonQuery();
                }
            }
            return RedirectToAction("StateList");
        }
        #endregion
        #region Add
        // This action displays the City Add/Edit form
        public IActionResult StateAddEdit(int? StateID)
        {
            // Load the dropdown list of countries
            //LoadCountryList();

            // Check if an edit operation is requested
            if (StateID.HasValue)
            {
                string connectionstr = _configuration.GetConnectionString("ConnectionString");
                DataTable dt = new DataTable();

                // Fetch city details by ID
                using (SqlConnection conn = new SqlConnection(connectionstr))
                {
                    conn.Open();
                    using (SqlCommand objCmd = conn.CreateCommand())
                    {
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.CommandText = "PR_LOC_State_SelectByPK";
                        objCmd.Parameters.Add("@StateID", SqlDbType.Int).Value = StateID;

                        using (SqlDataReader objSDR = objCmd.ExecuteReader())
                        {
                            dt.Load(objSDR); // Load data into DataTable
                        }
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    // Map data to StateModel
                    StateModel model = new StateModel();
                    foreach (DataRow dr in dt.Rows)
                    {
                        
                        model.StateID = Convert.ToInt32(dr["StateID"]);
                        model.StateName = dr["StateName"].ToString();

                        //model.CountryID = Convert.ToInt32(dr["CountryID"]);
                        model.StateCode = dr["CityCode"].ToString();
                        //ViewBag.StateList = GetStateByCountryID(model.CountryID); // Load states for selected country
                    }
                    //GetStatesByCountry(model.CountryID);
                    return View("StateAddEdit", model); // Return populated model to view
                }
            }

            return View("StateAddEdit"); // For adding a new city
        }

        #endregion

        #region Save
        // Save action handles both insert and update operations
        [HttpPost]
        public IActionResult Save(StateModel modelState)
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
                        if (modelState.StateID == null)
                        {
                            objCmd.CommandText = "PR_LOC_State_Insert";
                        }
                        else
                        {
                            objCmd.CommandText = "PR_LOC_State_Update";
                            objCmd.Parameters.Add("@StateID", SqlDbType.Int).Value = modelState.StateID;
                        }

                        // Pass parameters
                        objCmd.Parameters.Add("@StateName", SqlDbType.VarChar).Value = modelState.StateName;
                        objCmd.Parameters.Add("@StateCode", SqlDbType.VarChar).Value = modelState.StateCode;

                        //objCmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = modelState.CountryID;

                        objCmd.ExecuteNonQuery(); // Execute the query
                    }
                }

                TempData["StateInsertMsg"] = "Record Saved Successfully"; // Success message
                return RedirectToAction("StateList");
                // Redirect to city listing

            }

            //LoadCountryList(); // Reload dropdowns if validation fails
            return View("StateAddEdit", modelState);
        }
        #endregion
        #region GetStateByCountryID
        // Helper method to fetch states by country ID
        public List<StateDropDownModel> GetStateByCountryID(int CountryID)
        {
            string connectionstr = _configuration.GetConnectionString("ConnectionString");
            List<StateDropDownModel> loc_State = new List<StateDropDownModel>();

            using (SqlConnection conn = new SqlConnection(connectionstr))
            {
                conn.Open();
                using (SqlCommand objCmd = conn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "PR_LOC_State_SelectComboBoxByCountryID";
                    objCmd.Parameters.AddWithValue("@CountryID", CountryID);

                    using (SqlDataReader objSDR = objCmd.ExecuteReader())
                    {
                        if (objSDR.HasRows)
                        {
                            while (objSDR.Read())
                            {
                                loc_State.Add(new StateDropDownModel
                                {
                                    StateID = Convert.ToInt32(objSDR["StateID"]),
                                    StateName = objSDR["StateName"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            return loc_State;
        }
        #endregion
    }
}

