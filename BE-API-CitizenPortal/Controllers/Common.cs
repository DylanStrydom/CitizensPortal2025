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
using LuhnNet;
using Newtonsoft.Json;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using RestSharp;
using Nancy.Json;
using BE_API_CitizenPortal.Models;
using System.Security.Cryptography;

namespace BE_API_CitizenPortal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class Common : Controller
    {
        #region Declarations
        private readonly ILogger<Common> _logger;
        private readonly IConfiguration _configuration;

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
        public async Task<IActionResult> GetSiteDetails([FromHeader, Required] string UserMunicipality)
        {

            List<SiteDetails> LstsiteDetails = new List<SiteDetails>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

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
			var portalVirtualDirectory = appSettings.GetValue<string>("PortalVirtualDirectory");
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
							LatestNewsObj.ImagePath = portalUrl + portalVirtualDirectory + Reader["ImagePath"].ToString().Replace("..", "");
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
        /// <param name="Username">The Username of the logged in user.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CaptureLatestNews")]
        public async Task<IActionResult> CaptureLatestNews([FromBody, Required] LatestNews Model, [FromHeader, Required] string Username)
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
                    cmd.Parameters.AddWithValue("UploadedBy", Username);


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
                                     @"        Id, " +
                                     @" ISNULL(MunicipalityName, '') MunicipalityName " +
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
                            UsersObj.MunicipalityName = Reader["MunicipalityName"].ToString();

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
        public async Task<int> AddDepartment([FromBody, Required] Departments Model)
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

            Users UsersObj = null;

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT Id, Name + ' ' + Surname AS FullName, Username, " +
                                     @" Title, Initials, [Name], Surname, IdentificationType, ID_PassportNumber, " +
                                     @" ISNULL(HomeNumber, '') HomeNumber, ISNULL(WorkNumber, '') WorkNumber, " +
                                     @" ISNULL(MobileNumber, '') MobileNumber, ISNULL(Email, '') Email, " +
                                     @" ISNULL(NonStandAddLine1, '') NonStandAddLine1, ISNULL(NonStandAddLine2, '') NonStandAddLine2, " +
                                     @" ISNULL(NonStandAddLine3, '') NonStandAddLine3, ISNULL(DeliverySuburb, '') DeliverySuburb, " +
                                     @" ISNULL(DeliveryTown, '') DeliveryTown, ISNULL(DeliveryPostalCode, '') DeliveryPostalCode, " +
                                     @" ISNULL(PO_ADDNonStandAddLine1, '') PO_ADDNonStandAddLine1, ISNULL(PO_ADDNonStandAddLine2, '') PO_ADDNonStandAddLine2, " +
                                     @" ISNULL(PO_ADDNonStandAddLine3, '') PO_ADDNonStandAddLine3, ISNULL(PO_ADDDeliverySuburb, '') PO_ADDDeliverySuburb, " +
                                     @" ISNULL(PO_ADDDeliveryTown , '') PO_ADDDeliveryTown , ISNULL(PO_ADDDeliveryPostalCode , '') PO_ADDDeliveryPostalCode, " +
                                     @" ISNULL(MunicipalityName, '') MunicipalityName " +
                                     $" FROM AspNetUsers where EmailConfirmed = 1 AND UserName = '{UserName}' AND NormalizedPassword = '{CommonTasks.EncodeString(Password)}'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UsersObj = new Users
                            {
                                FullName = Reader["FullName"].ToString(),
                                UserID = Reader["Id"].ToString(),
                                Username = Reader["Username"].ToString(),
                                Title = Reader["Title"].ToString(),
                                Initials = Reader["Initials"].ToString(),
                                Name = Reader["Name"].ToString(),
                                Surname = Reader["Surname"].ToString(),
                                IdentificationType = Reader["IdentificationType"].ToString(),
                                ID_PassportNumber = Reader["ID_PassportNumber"].ToString(),
                                HomeNumber = Reader["HomeNumber"].ToString(),
                                WorkNumber = Reader["WorkNumber"].ToString(),
                                MobileNumber = Reader["MobileNumber"].ToString(),
                                Email = Reader["Email"].ToString(),
                                NonStandAddLine1 = Reader["NonStandAddLine1"].ToString(),
                                NonStandAddLine2 = Reader["NonStandAddLine2"].ToString(),
                                NonStandAddLine3 = Reader["NonStandAddLine3"].ToString(),
                                DeliverySuburb = Reader["DeliverySuburb"].ToString(),
                                DeliveryTown = Reader["DeliveryTown"].ToString(),
                                DeliveryPostalCode = Reader["DeliveryPostalCode"].ToString(),
                                PO_ADDNonStandAddLine1 = Reader["PO_ADDNonStandAddLine1"].ToString(),
                                PO_ADDNonStandAddLine2 = Reader["PO_ADDNonStandAddLine2"].ToString(),
                                PO_ADDNonStandAddLine3 = Reader["PO_ADDNonStandAddLine3"].ToString(),
                                PO_ADDDeliverySuburb = Reader["PO_ADDDeliverySuburb"].ToString(),
                                PO_ADDDeliveryTown = Reader["PO_ADDDeliveryTown"].ToString(),
                                PO_ADDDeliveryPostalCode = Reader["PO_ADDDeliveryPostalCode"].ToString(),
                                MunicipalityName = Reader["MunicipalityName"].ToString(),
                                ErrorMessage = string.Empty
                            };
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }

                if (UsersObj != null)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string SQLText = @" SELECT R.Name FROM AspNetUserRoles UR " +
                                         @"INNER JOIN AspNetRoles R ON UR.RoleId = R.Id " +
                                         @"INNER JOIN AspNetUsers U ON U.Id = UR.UserId " +
                                         $"WHERE U.UserName =  '{UserName}'";

                        SqlCommand cmd = new SqlCommand(SQLText, connection);

                        connection.Open();

                        SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                        if (Reader.HasRows)
                        {
                            UsersObj.RoleName = "Administrator";
                        }
                        else
                        {
                            UsersObj.RoleName = "Client";
                        }

                        connection.Close();
                        connection.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [ValidateLogin] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            if (UsersObj != null)
                return Ok(UsersObj);
            else
            {
                UsersObj = new Users
                {
                    ErrorMessage = "Please enter valid login detail"
                };

                return BadRequest(UsersObj);
            }
        }
        #endregion ValidateLogin

        #region GetUserProfile
        /// <summary>This Method is used to retrieve the details of users.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpGet]
        [Route("GetUserProfile")]
        public async Task<IActionResult> GetUserProfile([FromHeader, Required] string UserName)
        {
            Users UsersObj = null;

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT Id, Name + ' ' + Surname AS FullName, Username, " +
                                     @" Title, Initials, [Name], Surname, IdentificationType, ID_PassportNumber, " +
                                     @" ISNULL(HomeNumber, '') HomeNumber, ISNULL(WorkNumber, '') WorkNumber, " +
                                     @" ISNULL(MobileNumber, '') MobileNumber, ISNULL(Email, '') Email, " +
                                     @" ISNULL(NonStandAddLine1, '') NonStandAddLine1, ISNULL(NonStandAddLine2, '') NonStandAddLine2, " +
                                     @" ISNULL(NonStandAddLine3, '') NonStandAddLine3, ISNULL(DeliverySuburb, '') DeliverySuburb, " +
                                     @" ISNULL(DeliveryTown, '') DeliveryTown, ISNULL(DeliveryPostalCode, '') DeliveryPostalCode, " +
                                     @" ISNULL(PO_ADDNonStandAddLine1, '') PO_ADDNonStandAddLine1, ISNULL(PO_ADDNonStandAddLine2, '') PO_ADDNonStandAddLine2, " +
                                     @" ISNULL(PO_ADDNonStandAddLine3, '') PO_ADDNonStandAddLine3, ISNULL(PO_ADDDeliverySuburb, '') PO_ADDDeliverySuburb, " +
                                     @" ISNULL(PO_ADDDeliveryTown , '') PO_ADDDeliveryTown , ISNULL(PO_ADDDeliveryPostalCode , '') PO_ADDDeliveryPostalCode, " +
                                     @" ISNULL(MunicipalityName, '') MunicipalityName " +
                                     $" FROM AspNetUsers where UserName = '{UserName}'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UsersObj = new Users
                            {
                                FullName = Reader["FullName"].ToString(),
                                UserID = Reader["Id"].ToString(),
                                Username = Reader["Username"].ToString(),
                                Title = Reader["Title"].ToString(),
                                Initials = Reader["Initials"].ToString(),
                                Name = Reader["Name"].ToString(),
                                Surname = Reader["Surname"].ToString(),
                                IdentificationType = Reader["IdentificationType"].ToString(),
                                ID_PassportNumber = Reader["ID_PassportNumber"].ToString(),
                                HomeNumber = Reader["HomeNumber"].ToString(),
                                WorkNumber = Reader["WorkNumber"].ToString(),
                                MobileNumber = Reader["MobileNumber"].ToString(),
                                Email = Reader["Email"].ToString(),
                                NonStandAddLine1 = Reader["NonStandAddLine1"].ToString(),
                                NonStandAddLine2 = Reader["NonStandAddLine2"].ToString(),
                                NonStandAddLine3 = Reader["NonStandAddLine3"].ToString(),
                                DeliverySuburb = Reader["DeliverySuburb"].ToString(),
                                DeliveryTown = Reader["DeliveryTown"].ToString(),
                                DeliveryPostalCode = Reader["DeliveryPostalCode"].ToString(),
                                PO_ADDNonStandAddLine1 = Reader["PO_ADDNonStandAddLine1"].ToString(),
                                PO_ADDNonStandAddLine2 = Reader["PO_ADDNonStandAddLine2"].ToString(),
                                PO_ADDNonStandAddLine3 = Reader["PO_ADDNonStandAddLine3"].ToString(),
                                PO_ADDDeliverySuburb = Reader["PO_ADDDeliverySuburb"].ToString(),
                                PO_ADDDeliveryTown = Reader["PO_ADDDeliveryTown"].ToString(),
                                PO_ADDDeliveryPostalCode = Reader["PO_ADDDeliveryPostalCode"].ToString(),
                                MunicipalityName = Reader["MunicipalityName"].ToString(),
                                ErrorMessage = string.Empty
                            };
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }

                if (UsersObj != null)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string SQLText = @" SELECT R.Name FROM AspNetUserRoles UR " +
                                         @"INNER JOIN AspNetRoles R ON UR.RoleId = R.Id " +
                                         @"INNER JOIN AspNetUsers U ON U.Id = UR.UserId " +
                                         $"WHERE U.UserName =  '{UserName}'";

                        SqlCommand cmd = new SqlCommand(SQLText, connection);

                        connection.Open();

                        SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                        if (Reader.HasRows)
                        {
                            UsersObj.RoleName = "Administrator";
                        }
                        else
                        {
                            UsersObj.RoleName = "Client";
                        }

                        connection.Close();
                        connection.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetUsers] -- Controller [Common] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            if (UsersObj != null)
                return Ok(UsersObj);
            else
            {
                UsersObj = new Users
                {
                    ErrorMessage = "Please enter valid detail"
                };

                return BadRequest(UsersObj);
            }
        }
        #endregion GetUserProfile

        #region AccountLookup
        [HttpPost]
        [Route("AccountLookup")]
        public async Task<JsonResult> AccountLookup([FromHeader, Required] string referenceNumber, [FromHeader, Required] string amount)
        {
            try
            {
                double d;

                var luhn = Luhn.CalculateCheckDigit(referenceNumber);
                if (String.IsNullOrEmpty(referenceNumber))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The reference number field is required." });
                }

                if (String.IsNullOrEmpty(amount))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The Amount field is required." });
                }

                if (!double.TryParse(amount, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out d))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The Amount field is requires a numerical value." });
                }

                var securityToken = await GetAPIToken();
                var distributorId = Convert.ToInt32(_configuration.GetSection("DistributorId").Value);
                var productTypeId = Convert.ToInt32(_configuration.GetSection("ProductTypeId").Value);
                var Data = new
                {
                    distributorId = distributorId,
                    productTypeId = productTypeId,
                    parameter1 = $"{_configuration.GetSection("MunicipalityReference ").Value}{referenceNumber.TrimStart(new Char[] { '0' })}{Luhn.CalculateCheckDigit(referenceNumber)}",
                    parameter2 = "",
                    Amount = amount,
                };

                string jsonData = JsonConvert.SerializeObject(Data);

                var client = new RestClient(_configuration.GetSection("Utilipay").GetSection("API_BaseAddress").Value + "api/product/lookup");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Bearer " + securityToken);
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", jsonData, ParameterType.RequestBody);

                IRestResponse response = client.Execute(request);

                var results = new JavaScriptSerializer().Deserialize<AccountLookupResponse>(response.Content);

                return Json(new AccountLookupResponse()
                {
                    ReferenceNo = results.ReferenceNo,
                    extReferenceNo = results.extReferenceNo,
                    entity = results.entity,
                    convenienceFee = results.convenienceFee,
                    productName = results.productName,
                    parameter1 = results.parameter1,
                    parameter2 = results.parameter2,
                    error = results.error,
                    receipt = results.receipt,
                    dateTime = results.dateTime,
                });
            }
            catch (Exception Ex)
            {
                _logger.LogError($"Method [AccountLookup] -- Controller [Common] --- Error : {Ex.Message}");

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(new { errorMessage = "An error occurred please contact system administrator." });
            }
        }
        #endregion AccountLookup

        #region GetAPIToken
        private async Task<string> GetAPIToken()
        {
            var userName = _configuration.GetSection("Utilipay").GetSection("API_UserName").Value;
            var password = _configuration.GetSection("Utilipay").GetSection("API_Password").Value;
            using (var client = new HttpClient())
            {
                //setup client
                client.BaseAddress = new Uri(_configuration.GetSection("Utilipay").GetSection("API_BaseAddress").Value);
                client.DefaultRequestHeaders.Accept.Clear();
                client.Timeout = new TimeSpan(0, 0, 10);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                //setup login data
                var formContent = new FormUrlEncodedContent(new[]
                {
                         new KeyValuePair<string, string>("grant_type", "password"),
                         new KeyValuePair<string, string>("username", userName),
                         new KeyValuePair<string, string>("password", password),
                });
                try
                {
                    //send request
                    HttpResponseMessage responseMessage = await client.GetAsync("/api/Authorisation?username=" + userName + "&password=" + password);

                    //get access token from response body
                    var responseJson = await responseMessage.Content.ReadAsStringAsync();

                    return responseJson.Substring(1, responseJson.Length - 2);
                }
                catch
                {
                    return "An Error occurred, Please try again";
                }
            }
        }
        #endregion GetAPIToken

        #region RegisterUser
        /// <summary>This Method is used to Register User.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpPost]
        [Route("RegisterUser")]
        public async Task<IActionResult> RegisterUser([FromHeader, Required] string Title, [FromHeader, Required] string Initials, [FromHeader, Required] string Name, [FromHeader, Required] string Surname, [FromHeader, Required] string IdentificationType, [FromHeader, Required] string ID_PassportNumber, [FromHeader, Required] string MobileNumber, [FromHeader, Required] string Email, [FromHeader, Required] string Password)
        {
            Users UsersObj = null;
            try
            {
                string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT Id, Name + ' ' + Surname AS FullName, Username, " +
                                     @" Title, Initials, [Name], Surname, IdentificationType, ID_PassportNumber, " +
                                     @" ISNULL(MobileNumber, '') MobileNumber, ISNULL(Email, '') Email, " +
                                     @" ISNULL(MunicipalityName, '') MunicipalityName " +
                                     $" FROM AspNetUsers where UserName = '{Email}'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UsersObj = new Users
                            {
                                FullName = Reader["FullName"].ToString(),
                                UserID = Reader["Id"].ToString(),
                                Username = Reader["Username"].ToString(),
                                Title = Reader["Title"].ToString(),
                                Initials = Reader["Initials"].ToString(),
                                Name = Reader["Name"].ToString(),
                                Surname = Reader["Surname"].ToString(),
                                IdentificationType = Reader["IdentificationType"].ToString(),
                                ID_PassportNumber = Reader["ID_PassportNumber"].ToString(),
                                MobileNumber = Reader["MobileNumber"].ToString(),
                                Email = Reader["Email"].ToString(),
                                MunicipalityName = Reader["MunicipalityName"].ToString(),
                                ErrorMessage = string.Empty
                            };
                        }
                    }

                    connection.Close();

                    if (UsersObj != null)
                    {
                        UsersObj.ErrorMessage = "User already registered";
                        return BadRequest(UsersObj);
                    }

                    SQLText = @"     INSERT INTO  AspNetUsers" +
                                     @"                   (" +
                                     @"                      [Id]," +
                                     @"                      [Title]," +
                                     @"                      [Initials]," +
                                     @"                      [Name]," +
                                     @"                      [Surname]," +
                                     @"                      [IdentificationType]," +
                                     @"                      [ID_PassportNumber]," +
                                     @"                      [MobileNumber]," +
                                     @"                      [Email]," +
                                     @"                      [NormalizedPassword]," +
                                     @"                      [UserName]," +
                                     @"                      [NormalizedUserName]," +
                                     @"                      [NormalizedEmail]," +
                                     @"                      [EmailConfirmed]," +
                                     @"                      [PasswordHash]," +
                                     @"                      [SecurityStamp]," +
                                     @"                      [ConcurrencyStamp]," +
                                     @"                      [PhoneNumberConfirmed]," +
                                     @"                      [TwoFactorEnabled]," +
                                     @"                      [LockoutEnabled]," +
                                     @"                      [AccessFailedCount]" +
                                     @"                    )" +
                                     @"      SELECT           @UserId," +
                                     @"                       @Title," +
                                     @"                       @Initials," +
                                     @"                       @Name," +
                                     @"                       @Surname," +
                                     @"                       @IdentificationType," +
                                     @"                       @ID_PassportNumber," +
                                     @"                       @MobileNumber," +
                                     @"                       @Email," +
                                     @"                       @NormalizedPassword," +
                                     @"                       @UserName," +
                                     @"                       @NormalizedUserName," +
                                     @"                       @NormalizedEmail," +
                                     @"                       @EmailConfirmed," +
                                     @"                       @PasswordHash," +
                                     @"                       @SecurityStamp," +
                                     @"                       @ConcurrencyStamp," +
                                     @"                       @PhoneNumberConfirmed," +
                                     @"                       @TwoFactorEnabled," +
                                     @"                       @LockoutEnabled," +
                                     @"                       @AccessFailedCount";

                    cmd = new SqlCommand(SQLText, connection);

                    Guid UserId = Guid.NewGuid();
                    cmd.Parameters.AddWithValue("UserId", UserId);
                    cmd.Parameters.AddWithValue("Title", Title);
                    cmd.Parameters.AddWithValue("Initials", Initials);
                    cmd.Parameters.AddWithValue("Name", Name);
                    cmd.Parameters.AddWithValue("Surname", Surname);
                    cmd.Parameters.AddWithValue("IdentificationType", IdentificationType);
                    cmd.Parameters.AddWithValue("ID_PassportNumber", ID_PassportNumber);
                    cmd.Parameters.AddWithValue("MobileNumber", MobileNumber);
                    cmd.Parameters.AddWithValue("Email", Email);
                    cmd.Parameters.AddWithValue("NormalizedPassword", CommonTasks.EncodeString(Password));
                    cmd.Parameters.AddWithValue("UserName", Email);
                    cmd.Parameters.AddWithValue("NormalizedUserName", Email.ToUpper());
                    cmd.Parameters.AddWithValue("NormalizedEmail", Email.ToUpper());
                    cmd.Parameters.AddWithValue("EmailConfirmed", 0);
                    cmd.Parameters.AddWithValue("PasswordHash", CommonTasks.HashPassword(Password));
                    cmd.Parameters.AddWithValue("ConcurrencyStamp", UserId);
                    cmd.Parameters.AddWithValue("SecurityStamp", string.Concat(Array.ConvertAll(UserId.ToByteArray(), b => b.ToString("X2"))));
                    cmd.Parameters.AddWithValue("PhoneNumberConfirmed", 0);
                    cmd.Parameters.AddWithValue("TwoFactorEnabled", 0);
                    cmd.Parameters.AddWithValue("LockoutEnabled", 1);
                    cmd.Parameters.AddWithValue("AccessFailedCount", 0);

                    connection.Open();

                    await cmd.ExecuteNonQueryAsync();

                    SQLText = @" SELECT Id, Name + ' ' + Surname AS FullName, Username, " +
                              @" Title, Initials, [Name], Surname, IdentificationType, ID_PassportNumber, " +
                              @" ISNULL(MobileNumber, '') MobileNumber, ISNULL(Email, '') Email, " +
                              @" ISNULL(MunicipalityName, '') MunicipalityName " +
                              $" FROM AspNetUsers where UserName = '{Email}'";

                    cmd = new SqlCommand(SQLText, connection);

                    Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UsersObj = new Users
                            {
                                FullName = Reader["FullName"].ToString(),
                                UserID = Reader["Id"].ToString(),
                                Username = Reader["Username"].ToString(),
                                Title = Reader["Title"].ToString(),
                                Initials = Reader["Initials"].ToString(),
                                Name = Reader["Name"].ToString(),
                                Surname = Reader["Surname"].ToString(),
                                IdentificationType = Reader["IdentificationType"].ToString(),
                                ID_PassportNumber = Reader["ID_PassportNumber"].ToString(),
                                MobileNumber = Reader["MobileNumber"].ToString(),
                                Email = Reader["Email"].ToString(),
                                MunicipalityName = Reader["MunicipalityName"].ToString(),
                                ErrorMessage = "User registration successfull"
                            };
                        }
                    }

                    connection.Close();
                    connection.Dispose();

                    var appSettings = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
                    var smtpServer = appSettings.GetValue<string>("SMTP_Server");
                    var smtpPort = appSettings.GetValue<int>("SMTP_Port");
                    var smtpEnableSsl = appSettings.GetValue<bool>("SMTP_EnableSsl");
                    var smtpUsername = appSettings.GetValue<string>("SMTP_Username");
                    var smtpPassword = appSettings.GetValue<string>("SMTP_Password");
                    var smtpFromEmail = appSettings.GetValue<string>("SMTP_FromEmail");
                    var callbackUrl = appSettings.GetValue<string>("PortalUrl") + "/Identity/Account/ConfirmEmail?userId=" + UserId + "&code=Mobile-Registration";
                    await EmailSender.SendEmailAsync(Email, "Confirm your email",
                        $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>.",
                        smtpServer, smtpPort, smtpEnableSsl, smtpUsername, smtpPassword, smtpFromEmail);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [RegisterUser] -- Controller [Common] --- Error : {ex.Message}");

                UsersObj = new Users
                {
                    ErrorMessage = "User registration failed"
                };

                return BadRequest(UsersObj);
            }

            return Ok(UsersObj);
        }
        #endregion RegisterUser

        #region UpdatePersonalInformation
        /// <summary>This Method is used to Update Personal Information.</summary>
        /// <returns>An OkResult instance(Status 200) with the SiteDetails Model data.</returns>
        [HttpPost]
        [Route("UpdatePersonalInformation")]
        public async Task<IActionResult> UpdatePersonalInformation([FromHeader, Required] string HomeNumber, [FromHeader, Required] string WorkNumber, [FromHeader, Required] string MobileNumber, [FromHeader, Required] string Email, [FromHeader, Required] string ID_PassportNumber, [FromHeader, Required] string DeliveryPostalCode, [FromHeader, Required] string DeliverySuburb, [FromHeader, Required] string DeliveryTown, [FromHeader, Required] string NonStandAddLine1, [FromHeader, Required] string NonStandAddLine2, [FromHeader, Required] string NonStandAddLine3, [FromHeader, Required] string PO_ADDDeliveryPostalCode, [FromHeader, Required] string PO_ADDDeliverySuburb, [FromHeader, Required] string PO_ADDDeliveryTown, [FromHeader, Required] string PO_ADDNonStandAddLine1, [FromHeader, Required] string PO_ADDNonStandAddLine2, [FromHeader, Required] string PO_ADDNonStandAddLine3, [FromHeader, Required] string UserID)
        {
            Users UsersObj = null;
            try
            {
                string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" UPDATE AspNetUsers" +
                                     @" SET HomeNumber = @HomeNumber , " +
                                     @"     WorkNumber = @WorkNumber , " +
                                     @"     MobileNumber = @MobileNumber , " +
                                     @"     Email = @Email , " +
                                     @"     NormalizedEmail = @Email , " +
                                     @"     ID_PassportNumber = @ID_PassportNumber , " +
                                     @"     DeliveryPostalCode = @DeliveryPostalCode , " +
                                     @"     DeliverySuburb = @DeliverySuburb , " +
                                     @"     DeliveryTown = @DeliveryTown , " +
                                     @"     NonStandAddLine1 = @NonStandAddLine1 , " +
                                     @"     NonStandAddLine2 = @NonStandAddLine2 , " +
                                     @"     NonStandAddLine3 = @NonStandAddLine3 , " +
                                     @"     PO_ADDDeliveryPostalCode = @PO_ADDDeliveryPostalCode , " +
                                     @"     PO_ADDDeliverySuburb = @PO_ADDDeliverySuburb , " +
                                     @"     PO_ADDDeliveryTown = @PO_ADDDeliveryTown , " +
                                     @"     PO_ADDNonStandAddLine1 = @PO_ADDNonStandAddLine1 , " +
                                     @"     PO_ADDNonStandAddLine2 = @PO_ADDNonStandAddLine2 , " +
                                     @"     PO_ADDNonStandAddLine3 = @PO_ADDNonStandAddLine3 " +
                                     @" WHERE Id = @UserID";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("HomeNumber", HomeNumber);
                    cmd.Parameters.AddWithValue("WorkNumber", WorkNumber);
                    cmd.Parameters.AddWithValue("MobileNumber", MobileNumber);
                    cmd.Parameters.AddWithValue("Email", Email);
                    cmd.Parameters.AddWithValue("NormalizedEmail", Email.ToUpper());
                    cmd.Parameters.AddWithValue("ID_PassportNumber", ID_PassportNumber);
                    cmd.Parameters.AddWithValue("DeliveryPostalCode", DeliveryPostalCode);
                    cmd.Parameters.AddWithValue("DeliverySuburb", DeliverySuburb);
                    cmd.Parameters.AddWithValue("DeliveryTown", DeliveryTown);
                    cmd.Parameters.AddWithValue("NonStandAddLine1", NonStandAddLine1);
                    cmd.Parameters.AddWithValue("NonStandAddLine2", NonStandAddLine2);
                    cmd.Parameters.AddWithValue("NonStandAddLine3", NonStandAddLine3);
                    cmd.Parameters.AddWithValue("PO_ADDDeliveryPostalCode", PO_ADDDeliveryPostalCode);
                    cmd.Parameters.AddWithValue("PO_ADDDeliverySuburb", PO_ADDDeliverySuburb);
                    cmd.Parameters.AddWithValue("PO_ADDDeliveryTown", PO_ADDDeliveryTown);
                    cmd.Parameters.AddWithValue("PO_ADDNonStandAddLine1", PO_ADDNonStandAddLine1);
                    cmd.Parameters.AddWithValue("PO_ADDNonStandAddLine2", PO_ADDNonStandAddLine2);
                    cmd.Parameters.AddWithValue("PO_ADDNonStandAddLine3", PO_ADDNonStandAddLine3);
                    cmd.Parameters.AddWithValue("UserID", UserID);

                    connection.Open();

                    await cmd.ExecuteNonQueryAsync();

                    SQLText = @" SELECT Id, ID_PassportNumber, " +
                                     @" ISNULL(HomeNumber, '') HomeNumber, ISNULL(WorkNumber, '') WorkNumber, " +
                                     @" ISNULL(MobileNumber, '') MobileNumber, ISNULL(Email, '') Email, " +
                                     @" ISNULL(NonStandAddLine1, '') NonStandAddLine1, ISNULL(NonStandAddLine2, '') NonStandAddLine2, " +
                                     @" ISNULL(NonStandAddLine3, '') NonStandAddLine3, ISNULL(DeliverySuburb, '') DeliverySuburb, " +
                                     @" ISNULL(DeliveryTown, '') DeliveryTown, ISNULL(DeliveryPostalCode, '') DeliveryPostalCode, " +
                                     @" ISNULL(PO_ADDNonStandAddLine1, '') PO_ADDNonStandAddLine1, ISNULL(PO_ADDNonStandAddLine2, '') PO_ADDNonStandAddLine2, " +
                                     @" ISNULL(PO_ADDNonStandAddLine3, '') PO_ADDNonStandAddLine3, ISNULL(PO_ADDDeliverySuburb, '') PO_ADDDeliverySuburb, " +
                                     @" ISNULL(PO_ADDDeliveryTown , '') PO_ADDDeliveryTown , ISNULL(PO_ADDDeliveryPostalCode , '') PO_ADDDeliveryPostalCode " +
                                     $" FROM AspNetUsers where Id = '{UserID}'";

                    cmd = new SqlCommand(SQLText, connection);

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UsersObj = new Users
                            {
                                UserID = Reader["Id"].ToString(),
                                ID_PassportNumber = Reader["ID_PassportNumber"].ToString(),
                                HomeNumber = Reader["HomeNumber"].ToString(),
                                WorkNumber = Reader["WorkNumber"].ToString(),
                                MobileNumber = Reader["MobileNumber"].ToString(),
                                Email = Reader["Email"].ToString(),
                                NonStandAddLine1 = Reader["NonStandAddLine1"].ToString(),
                                NonStandAddLine2 = Reader["NonStandAddLine2"].ToString(),
                                NonStandAddLine3 = Reader["NonStandAddLine3"].ToString(),
                                DeliverySuburb = Reader["DeliverySuburb"].ToString(),
                                DeliveryTown = Reader["DeliveryTown"].ToString(),
                                DeliveryPostalCode = Reader["DeliveryPostalCode"].ToString(),
                                PO_ADDNonStandAddLine1 = Reader["PO_ADDNonStandAddLine1"].ToString(),
                                PO_ADDNonStandAddLine2 = Reader["PO_ADDNonStandAddLine2"].ToString(),
                                PO_ADDNonStandAddLine3 = Reader["PO_ADDNonStandAddLine3"].ToString(),
                                PO_ADDDeliverySuburb = Reader["PO_ADDDeliverySuburb"].ToString(),
                                PO_ADDDeliveryTown = Reader["PO_ADDDeliveryTown"].ToString(),
                                PO_ADDDeliveryPostalCode = Reader["PO_ADDDeliveryPostalCode"].ToString(),
                                ErrorMessage = "User personal information updated successfully"
                            };
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [RegisterUser] -- Controller [Common] --- Error : {ex.Message}");

                UsersObj = new Users
                {
                    ErrorMessage = "User personal information did not updated successfully"
                };

                return BadRequest(UsersObj);
            }

            return Ok(UsersObj);
        }
        #endregion UpdatePersonalInformation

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

        public static string HashPassword(string password)
        {
            byte[] salt;
            byte[] buffer2;
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, 0x10, 0x3e8))
            {
                salt = bytes.Salt;
                buffer2 = bytes.GetBytes(0x20);
            }
            byte[] dst = new byte[0x31];
            Buffer.BlockCopy(salt, 0, dst, 1, 0x10);
            Buffer.BlockCopy(buffer2, 0, dst, 0x11, 0x20);
            return Convert.ToBase64String(dst);
        }
    }

    #endregion
}
