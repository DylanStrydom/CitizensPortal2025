using BE_API_CitizenPortal.Models.Common;
using BE_API_CitizenPortal.Models.Statement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using static BE_API_CitizenPortal.Models.Common.Common;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace BE_API_CitizenPortal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class Common : Controller
    {
        #region Declarations
        private readonly ILogger<Common> _logger;
        private IConfiguration _configuration;

        #endregion Declarations

        #region Constructor
        public Common(ILogger<Common> logger, IConfiguration iConfig)
        {
            _logger = logger;
            _configuration = iConfig;
        }
        #endregion Constructor

        #region API Calls

        #region GetSiteDetails
        /// <summary>This Method is used to retrieve the details of the hosted site.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpGet]
        [Route("GetSiteDetails")]
        public async Task<IActionResult> GetSiteDetails()
        {

            List<SiteDetails> LstsiteDetails = new List<SiteDetails>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"SELECT  KeyName, " +
                                     @"KeyValue " +
                                     @"FROM AAAA_ConfigSettings " +
                                     @"WHERE KeyName = 'MuniName' " +
                                     @"OR KeyName = 'ActiveFinYear'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            SiteDetails siteDetailsObj = new SiteDetails();
                            siteDetailsObj.KeyName = Reader["KeyName"].ToString();
                            siteDetailsObj.KeyValue = Reader["KeyValue"].ToString();

                            LstsiteDetails.Add(siteDetailsObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetSiteDetails] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(LstsiteDetails);
        }
        #endregion GetSiteDetails

        #region GetAllLatestNews
        /// <summary>This Method is used to retrieve All the latest news data..</summary>
        /// <returns>An OkResult instance(Status 200) with the LatestNews Model data.</returns>
        [HttpGet]
        [Route("GetAllLatestNews")]
        public async Task<IActionResult> GetAllLatestNews()
        {

            List<LatestNews> LstLatestNews = new List<LatestNews>();
            var appSettings = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var portalUrl = appSettings.GetValue<string>("PortalUrl");
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT [NewsID], " +
                                     @"        [Description]," +
                                     @"        [Message] ," +
                                     @"        [ImagePath]," +
                                     @"        [Islatest]," +
                                     @"        CONVERT(VARCHAR,UploadDate,101) AS [UploadDate]," +
                                     @"        [UploadedBy]" +
                                     @" FROM CP_LatestNews" +
                                     @" WHERE IsLatest = 1" +
                                     @" ORDER BY UploadDate DESC ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            LatestNews LatestNewsObj = new LatestNews();
                            LatestNewsObj.NewsID = int.Parse(Reader["NewsID"].ToString());
                            LatestNewsObj.Description = Reader["Description"].ToString();
                            LatestNewsObj.Message = Reader["Message"].ToString();
                            LatestNewsObj.ImagePath = portalUrl + Reader["ImagePath"].ToString().Replace("..", "");
                            LatestNewsObj.IsLatest = bool.Parse(Reader["Islatest"].ToString());
                            LatestNewsObj.UploadDate = Reader["UploadDate"].ToString();
                            LatestNewsObj.UploadBy = Reader["UploadedBy"].ToString();

                            LstLatestNews.Add(LatestNewsObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAllLatestNews] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(LstLatestNews);
        }
        #endregion GetAllLatestNews

        #region CaptureLatestNews
        /// <summary>This API Method is used to insert a news article.</summary>
        /// <param name="Model">The LatestNews class containing all data needed to be inserted.</param>
        /// <param name="UserID">The UserID of the logged in user.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CaptureLatestNews")]
        public async Task<IActionResult> CaptureLatestNews([FromBody, Required] LatestNews Model, [FromHeader, Required] string UserID)
        {
            Model = Model ?? throw new NullReferenceException("The LatestNews is empty.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int NewsID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_LatestNews" +
                                     @"                   (" +
                                     @"                      [Description]," +
                                     @"                      [Message]," +
                                     @"                      [ImagePath]," +
                                     @"                      [Islatest]," +
                                     @"                      [UploadDate]," +
                                     @"                      [UploadedBy]" +
                                     @"                    )" +
                                     @"      OUTPUT Inserted.NewsID" +
                                     @"      SELECT           @Description," +
                                     @"                       @Message," +
                                     @"                       @ImagePath," +
                                     @"                       @Islatest," +
                                     @"                       GETDATE()," +
                                     @"                       @UploadedBy";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("Description", Model.Description);
                    cmd.Parameters.AddWithValue("Message", Model.Message);
                    cmd.Parameters.AddWithValue("ImagePath", " ");
                    cmd.Parameters.AddWithValue("Islatest", Model.IsLatest);
                    cmd.Parameters.AddWithValue("UploadedBy", UserID);


                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            NewsID = int.Parse(Reader["NewsID"].ToString());
                        }
                    }

                    Model.ImagePath = Model.ImagePath.Replace("[NewsID]", NewsID.ToString());

                    cmd = new SqlCommand($"  UPDATE CP_LatestNews  SET ImagePath = '{Model.ImagePath}'  WHERE NewsID = {NewsID} ", connection);
                    cmd.ExecuteNonQuery();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CaptureLatestNews] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(NewsID);
        }
        #endregion CaptureLatestNews

        #region GetUsers
        /// <summary>This Method is used to retrieve the details of users.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpGet]
        [Route("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {

            List<Users> LstUsers = new List<Users>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT Name +' ' + Surname AS FullName, " +
                                     @"        Id " +
                                     @" FROM AspNetUsers";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Users UsersObj = new Users();
                            UsersObj.FullName = Reader["FullName"].ToString();
                            UsersObj.UserID = Reader["Id"].ToString();

                            LstUsers.Add(UsersObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetUsers] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(LstUsers);
        }
        #endregion GetUsers

        #region  AddDepartment
        /// <summary></summary>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("AddDepartment")]
        public async Task<int> UpdateQueryAndComplaint([FromBody, Required] Departments Model)
        {
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int res = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesAndComplaints_AddDepartments", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("DepartmentCode", Model.DepartmentCode);
                    cmd.Parameters.AddWithValue("DepartmentName", Model.DepartmentName);
                    cmd.Parameters.AddWithValue("DepartmentDescription", Model.DepartmentDescription);
                    cmd.Parameters.AddWithValue("UserID", Model.DepartmentAdminUsername);

                    connection.Open();

                    res = cmd.ExecuteNonQuery();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [AddDepartment] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                throw ex;
            }

            return await Task.FromResult(res);
        }
        #endregion AddDepartment

        #region ValidateLogin
        /// <summary>This Method is used to validate Login.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpPost]
        [Route("ValidateLogin")]
        public async Task<IActionResult> ValidateLogin([FromHeader, Required] string UserName, [FromHeader, Required] string Password)
        {

            List<Users> LstUsers = new List<Users>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = $" SELECT Id, Name + ' ' + Surname AS FullName FROM AspNetUsers where UserName = '{UserName}' AND NormalizedPassword = '{CommonTasks.EncodeString(Password)}'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Users UsersObj = new Users();
                            UsersObj.FullName = Reader["FullName"].ToString();
                            UsersObj.UserID = Reader["Id"].ToString();

                            LstUsers.Add(UsersObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [ValidateLogin] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            if (LstUsers != null && LstUsers.Count > 0)
                return Ok(LstUsers);
            else
                return StatusCode(StatusCodes.Status404NotFound, "Please enter valid login detail.");
        }
        #endregion ValidateLogin

        #endregion API Calls
    }

    #region "Encrypt and Decrypt"

    public class CommonTasks
    {
        public static string EncodeString(string toEncode)
        {
            var toEncodeAsBytes = Encoding.ASCII.GetBytes(toEncode);
            var returnValue = Convert.ToBase64String(toEncodeAsBytes);
            return returnValue;
        }

        public static string DecodeString(string encodeData)
        {
            string returnValue;
            if (IsBase64String(encodeData))
            {
                var encodeDataAsBytes = Convert.FromBase64String(encodeData);
                returnValue = Encoding.ASCII.GetString(encodeDataAsBytes);
            }
            else
            {
                returnValue = encodeData;
            }

            return returnValue;
        }

        public static bool IsBase64String(string s)
        {
            s = s.Trim();
            return (s.Length % 4 == 0) && Regex.IsMatch(s, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);

        }

        public static NameValueCollection ConvertQueryString(string queryString)
        {
            NameValueCollection kv = new NameValueCollection();
            string[] pairs = queryString.Split('&');
            foreach (string pair in pairs)
            {
                string[] kvPair = pair.Split('=');
                if (kvPair.Length > 1)
                    kv.Add(kvPair[0], kvPair[1]);
            }
            return kv;
        }
    }

    #endregion
}
