using BE_API_CitizenPortal.Models.QueriesAndComplaints;
using BE_API_CitizenPortal.Models.Statement;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;

using static BE_API_CitizenPortal.Models.Common.Common;

namespace BE_API_CitizenPortal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class QueriesAndComplaints : Controller
    {
        #region Declarations
        private readonly ILogger<QueriesAndComplaints> _logger;
        private IConfiguration _configuration;

        #endregion Declarations

        #region Constructor
        public QueriesAndComplaints(ILogger<QueriesAndComplaints> logger, IConfiguration iConfig)
        {
            _logger = logger;
            _configuration = iConfig;
        }
        #endregion Constructor

        #region API Calls

        #region CreateLogRequestAccountHolder
        /// <summary>This API Method is used to insert a request made by an Account Holder.</summary>
        /// <param name="Model">The LogRequestViewModel class containing all data needed to be inserted</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CreateLogRequestAccountHolder")]
        public async Task<IActionResult> CreateLogRequestAccountHolder([FromBody, Required] LogRequestViewModel Model)
        {
            Model = Model ?? throw new NullReferenceException("The LogRequestViewModel is empty.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int RequestID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_QueriesAndRequests_Requests" +
                                     @"                   (" +
                                     @"                      [CustomerType]," +
                                     @"                      [AccountNumber]," +
                                     @"                      [Name_Surname]," +
                                     @"                      [ID_RegNumber]," +
                                     @"                      [MobileNumber]," +
                                     @"                      [EmailAddress]," +
                                     @"                      [Type_Details]," +
                                     @"                      [SelectedCommunicationPreference]," +
                                     @"                      [CommunicationPreference]," +
                                     @"                      [Description]," +
                                     @"                      [FollowUpRequest]," +
                                     @"                      [ProgressStatus]," +
                                     @"                      [RequestedBy]," +
                                     @"                      [RequestDate]," +
                                     @"                      [LastModifiedBy]," +
                                     @"                      [LastModifiedDate]" +
                                     @"                    )" +
                                     @"      OUTPUT Inserted.RequestID" +
                                     @"       " +
                                     @"      SELECT           @CustomerType," +
                                     @"                       @AccountNumber," +
                                     @"                       @Surname_Name," +
                                     @"                       @ID_RegNumber," +
                                     @"                       @MobileNumber," +
                                     @"                       @EmailAddress," +
                                     @"                       @Type_Details," +
                                     @"                       @SelectedCommunicationPreference," +
                                     @"                       @CommunicationPreference," +
                                     @"                       @Description," +
                                     @"                       0," +
                                     @"                       'PENDING'," +
                                     @"                       @RequestedBy," +
                                     @"                       GETDATE()," +
                                     @"                       NULL," +
                                     @"                       NULL ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("CustomerType", Model.CustomerType);
                    cmd.Parameters.AddWithValue("AccountNumber", Model.AccountNumber);
                    cmd.Parameters.AddWithValue("Surname_Name", Model.Name_Surname);
                    cmd.Parameters.AddWithValue("ID_RegNumber", Model.ID_PassportNumber);
                    cmd.Parameters.AddWithValue("MobileNumber", Model.MobileNumber);
                    cmd.Parameters.AddWithValue("EmailAddress", Model.Email);
                    cmd.Parameters.AddWithValue("Type_Details", Model.TypeOfRequest);
                    cmd.Parameters.AddWithValue("CommunicationPreference", Model.CommunicationPreference);
                    cmd.Parameters.AddWithValue("SelectedCommunicationPreference", Model.SelectedCommunicationPreference);
                    cmd.Parameters.AddWithValue("Description", Model.Description);
                    cmd.Parameters.AddWithValue("RequestedBy", Model.Email);


                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            RequestID = int.Parse(Reader["RequestID"].ToString());
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CreateLogRequestAccountHolder] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            RequestedId request = new RequestedId
            {
                ID = RequestID
            };

            return Ok(request);
        }
        #endregion CreateLogRequestAccountHolder

        #region CreateLogRequestNonAccountHolder
        /// <summary>This API Method is used to insert a request made by a Non Account Holder.</summary>
        /// <param name="Model">The LogRequestViewModel class containing all data needed to be inserted</param>
        /// <returns>An OkResult instance(Status 200) if successful.</returns>
        [HttpPost]
        [Route("CreateLogRequestNonAccountHolder")]
        public async Task<IActionResult> CreateLogRequestNonAccountHolder([FromBody, Required] LogRequestViewModel Model, [FromHeader, Required] string Username)
        {
            Model = Model ?? throw new NullReferenceException("The LogRequestViewModel is empty.");
            Username = Username ?? throw new NullReferenceException("The Username is a required field.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int RequestID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_QueriesAndRequests_Requests" +
                                     @"                   (" +
                                     @"                      [CustomerType]," +
                                     @"                      [AccountNumber]," +
                                     @"                      [Name_Surname]," +
                                     @"                      [ID_RegNumber]," +
                                     @"                      [MobileNumber]," +
                                     @"                      [EmailAddress]," +
                                     @"                      [Type_Details]," +
                                     @"                      [SelectedCommunicationPreference]," +
                                     @"                      [CommunicationPreference]," +
                                     @"                      [Description]," +
                                     @"                      [FollowUpRequest]," +
                                     @"                      [ProgressStatus]," +
                                     @"                      [RequestedBy]," +
                                     @"                      [RequestDate]," +
                                     @"                      [LastModifiedBy]," +
                                     @"                      [LastModifiedDate]" +
                                     @"                    )" +
                                     @"      OUTPUT Inserted.RequestID" +
                                     @"       " +
                                     @"      SELECT           @CustomerType," +
                                     @"                       NULL ," +
                                     @"                       @Surname_Name," +
                                     @"                       @ID_RegNumber," +
                                     @"                       @MobileNumber," +
                                     @"                       @EmailAddress," +
                                     @"                       @Type_Details," +
                                     @"                       NULL ," +
                                     @"                       @CommunicationPreference," +
                                     @"                       @Description," +
                                     @"                       0," +
                                     @"                       'PENDING'," +
                                     @"                       @RequestedBy," +
                                     @"                       GETDATE()," +
                                     @"                       NULL," +
                                     @"                       NULL ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("CustomerType", Model.CustomerType);
                    cmd.Parameters.AddWithValue("Surname_Name", Model.Name_Surname);
                    cmd.Parameters.AddWithValue("ID_RegNumber", Model.ID_PassportNumber);
                    cmd.Parameters.AddWithValue("MobileNumber", Model.MobileNumber);
                    cmd.Parameters.AddWithValue("EmailAddress", Model.Email);
                    cmd.Parameters.AddWithValue("Type_Details", Model.TypeOfRequest);
                    cmd.Parameters.AddWithValue("CommunicationPreference", Model.CommunicationPreference);
                    cmd.Parameters.AddWithValue("Description", Model.Description);
                    cmd.Parameters.AddWithValue("RequestedBy", Username);


                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            RequestID = int.Parse(Reader["RequestID"].ToString());
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CreateLogRequestNonAccountHolder] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            RequestedId request = new RequestedId
            {
                ID = RequestID
            };

            return Ok(request);
        }
        #endregion CreateLogRequestNonAccountHolder

        #region GetQueriesAndComplaints
        /// <summary>This method is used to retrieve the all the queries and complaints logged by a user.</summary>
        /// <param name="Username">The Username of the logged in user of the Citizen Portal.</param>
        /// <returns>A list of the UserQueriesAndComplaints model data.</returns>
        [HttpGet]
        [Route("GetQueriesAndComplaints")]
        public async Task<IActionResult> GetQueriesAndComplaints([FromHeader, Required] string Username)
        {
            Username = Username ?? throw new NullReferenceException("The Username parameter is required");

            List<UserQueriesAndComplaints> lstQueries = new List<UserQueriesAndComplaints>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetQueriesComplaintsByUser_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("User", Username);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UserQueriesAndComplaints Queries = new UserQueriesAndComplaints();
                            Queries.RequestID = int.Parse(Reader["RequestID"].ToString());
                            Queries.CustomerType = Reader["CustomerType"].ToString();
                            Queries.AccountNumber = Reader["AccountNumber"].ToString();
                            Queries.Name_Surname = Reader["Name_Surname"].ToString();
                            Queries.ID_PassportNumber = Reader["ID_RegNumber"].ToString();
                            Queries.MobileNumber = Reader["MobileNumber"].ToString();
                            Queries.Email = Reader["EmailAddress"].ToString();
                            Queries.TypeOfRequest = Reader["Type_Details"].ToString();
                            Queries.SelectedCommunicationPreference = Reader["SelectedCommunicationPreference"].ToString();
                            Queries.CommunicationPreference = Reader["CommunicationPreference"].ToString();
                            Queries.Description = Reader["Description"].ToString();
                            Queries.FollowUpRequest = bool.Parse(Reader["FollowUpRequest"].ToString());
                            Queries.ProgressStatus = Reader["ProgressStatus"].ToString();
                            Queries.RequestedBy = Reader["RequestedBy"].ToString();
                            Queries.RequestedDate = Reader["RequestDate"].ToString();
                            Queries.LastModifiedBy = Reader["LastModifiedBy"].ToString();
                            Queries.LastModifiedDate = Reader["LastModifiedDate"].ToString();

                            lstQueries.Add(Queries);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetQueriesAndComplaints] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(lstQueries);
        }
        #endregion GetQueriesAndComplaints

        #region CreateLogRequestFiles
        /// <summary>This API method is used to store the details of the files uploaded to a logged request.</summary>
        /// <param name="Model">The MeterReadingFile class containing all data needed to be inserted.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CreateLogRequestFiles")]
        public async Task<IActionResult> CreateLogRequestFiles([FromBody] QueriesAndComplaintFile Model)
        {
            Model = Model ?? throw new NullReferenceException("The Queries And Complaint File is empty.");
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_QueriesAndRequests_RequestsFiles" +
                                     @"  ( " +
                                     @"       [RequestID] " +
                                     @"      ,[FileName] " +
                                     @"      ,[FileData] " +
                                     @"      ,[FileMimeType] " +
                                     @"      ,[UploadDate]   " +
                                     @"  ) " +
                                     @"  SELECT         @RequestID " +
                                     @"                ,@FileName " +
                                     @"                ,@FileData " +
                                     @"                ,@FileMimeType " +
                                     @"                ,GETDATE()";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    string RequestID = Model.RequestID.ToString();
                    string FileName = Model.FileName;
                    byte[] fileBytes = Model.FileData;
                    string FileMimeType = Model.FileMimeType;

                    cmd.Parameters.AddWithValue("RequestID", RequestID);
                    cmd.Parameters.AddWithValue("FileData", fileBytes);
                    cmd.Parameters.AddWithValue("FileMimeType", FileMimeType);
                    cmd.Parameters.AddWithValue("FileName", FileName);

                    connection.Open();

                    int result = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CreateLogRequestFiles] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            Success success = new Success
            {
                Stauts = "Success"
            };

            return StatusCode(StatusCodes.Status200OK, success);
        }
        #endregion CreateLogRequestFiles

        #region CreateLogRequestFilesForMobile
        /// <summary>This API method is used to store the details of the files uploaded to a logged request.</summary>
        /// <param name="RequestID">The RequestID of the entry in the database</param>
        /// <param name="FileMimeType">The type of the file</param>
        /// <param name="file">The path of the file where it resides</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CreateLogRequestFilesForMobile")]
        public async Task<IActionResult> CreateLogRequestFilesForMobile([FromForm] string RequestID, [FromForm] UploadPhotoRequest file)
        {
            RequestID = RequestID ?? throw new NullReferenceException("The Request ID field is required");
            file = file ?? throw new NullReferenceException("The Queries and Complaints File is required");
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_QueriesAndRequests_RequestsFiles" +
                                     @"  ( " +
                                     @"       [RequestID] " +
                                     @"      ,[FileName] " +
                                     @"      ,[FileData] " +
                                     @"      ,[FileMimeType] " +
                                     @"      ,[UploadDate]   " +
                                     @"  ) " +
                                     @"  SELECT         @RequestID " +
                                     @"                ,@FileName " +
                                     @"                ,@FileData " +
                                     @"                ,@FileMimeType " +
                                     @"                ,GETDATE()";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    byte[] fileBytes = null;
                    string FileName = file.File.FileName;
                    string FileMimeType = file.File.ContentType;
                    using (var ms = new MemoryStream())
                    {
                        file.File.CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }

                    cmd.Parameters.AddWithValue("RequestID", RequestID);
                    cmd.Parameters.AddWithValue("FileData", fileBytes);
                    cmd.Parameters.AddWithValue("FileMimeType", FileMimeType);
                    cmd.Parameters.AddWithValue("FileName", FileName);

                    connection.Open();

                    int result = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CreateLogRequestFiles] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            Success success = new Success
            {
                Stauts = "Success"
            };

            return StatusCode(StatusCodes.Status200OK, success);
        }
        #endregion CreateLogRequestFiles

        #region GetAllQueriesAndComplaints
        /// <summary>This method is used to retrieve the all the queries and complaints logged by all user.</summary>
        /// <returns>A list of the UserQueriesAndComplaints model data.</returns>
        [HttpGet]
        [Route("GetAllQueriesAndComplaints")]
        public async Task<IActionResult> GetAllQueriesAndComplaints([FromHeader, Required] string UserId)
        {
            List<UserQueriesAndComplaints> lstQueries = new List<UserQueriesAndComplaints>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetAllQueriesComplaints_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("UserId", UserId);
                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UserQueriesAndComplaints Queries = new UserQueriesAndComplaints();
                            Queries.RequestID = int.Parse(Reader["RequestID"].ToString());
                            Queries.CustomerType = Reader["CustomerType"].ToString();
                            Queries.AccountNumber = Reader["AccountNumber"].ToString();
                            Queries.Name_Surname = Reader["Name_Surname"].ToString();
                            Queries.ID_PassportNumber = Reader["ID_RegNumber"].ToString();
                            Queries.MobileNumber = Reader["MobileNumber"].ToString();
                            Queries.Email = Reader["EmailAddress"].ToString();
                            Queries.TypeOfRequest = Reader["Type_Details"].ToString();
                            Queries.SelectedCommunicationPreference = Reader["SelectedCommunicationPreference"].ToString();
                            Queries.CommunicationPreference = Reader["CommunicationPreference"].ToString();
                            Queries.Description = Reader["Description"].ToString();
                            Queries.FollowUpRequest = bool.Parse(Reader["FollowUpRequest"].ToString());
                            Queries.ProgressStatus = Reader["ProgressStatus"].ToString();
                            Queries.RequestedBy = Reader["RequestedBy"].ToString();
                            Queries.RequestedDate = Reader["RequestDate"].ToString();
                            Queries.LastModifiedBy = Reader["LastModifiedBy"].ToString();
                            Queries.LastModifiedDate = Reader["LastModifiedDate"].ToString();
                            Queries.DepartmentName = Reader["DepartmentName"].ToString();

                            lstQueries.Add(Queries);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAllQueriesAndComplaints] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(lstQueries);
        }
        #endregion GetAllQueriesAndComplaints

        #region UpdateQueryAndComplaintStatusToInProgress
        /// <summary>This method is used to Update the progress status of the record to IN PROGRESS</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <param name="Username">The Username of the logged in user of the Citizen Portal.</param>
        /// <returns>An OkResult instance(Status 200) if successful.</returns>
        [HttpPost]
        [Route("UpdateQueryAndComplaintStatusToInProgress")]
        public async Task<IActionResult> UpdateQueryAndComplaintStatusToInProgress([FromHeader, Required] string RequestID, [FromHeader, Required] string Username)
        {
            RequestID = RequestID ?? throw new NullReferenceException("The RequestID is a required fields.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" UPDATE CP_QueriesAndRequests_Requests" +
                                     @" SET ProgressStatus = 'IN PROGRESS' , " +
                                     @"     FollowUpRequest = 0 , " +
                                     @"     LastModifiedBy = @LastModifiedBy , " +
                                     @"     LastModifiedDate = GETDATE() " +
                                     @" WHERE RequestID = @RequestID";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("RequestID", RequestID);
                    cmd.Parameters.AddWithValue("LastModifiedBy", Username);

                    connection.Open();

                    int result = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [UpdateQueryAndComplaintStatusToInProgress] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok();
        }
        #endregion UpdateQueryAndComplaintStatusToInProgress

        #region UpdateQueryAndComplaintStatusToResolved
        /// <summary>This method is used to Update the progress status of the record to RESOLVED.</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <param name="Username">The Username of the logged in user of the Citizen Portal.</param>
        /// <returns>An OkResult instance(Status 200) if successful.</returns>
        [HttpPost]
        [Route("UpdateQueryAndComplaintStatusToResolved")]
        public async Task<IActionResult> UpdateQueryAndComplaintStatusToResolved([FromHeader, Required] string RequestID, [FromHeader, Required] string Username)
        {
            RequestID = RequestID ?? throw new NullReferenceException("The RequestID is a required fields.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" UPDATE CP_QueriesAndRequests_Requests" +
                                     @" SET ProgressStatus = 'RESOLVED' ," +
                                     @"     FollowUpRequest = 0 , " +
                                     @"     LastModifiedBy = @LastModifiedBy , " +
                                     @"     LastModifiedDate = GETDATE() " +
                                     @" WHERE RequestID = @RequestID";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("RequestID", RequestID);
                    cmd.Parameters.AddWithValue("LastModifiedBy", Username);

                    connection.Open();

                    int result = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [UpdateQueryAndComplaintStatusToResolved] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok();
        }
        #endregion UpdateQueryAndComplaintStatusToResolved

        #region GetDepartments
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDepartments")]
        public async Task<List<Departments>> GetDepartments()
        {
            List<Departments> lstDepartments = new List<Departments>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT a.DepartmentID " +
                                     @"       ,a.DepartmentCode " +
                                     @"       ,a.DepartmentName " +
                                     @"       ,a.DepartmentDescription " +
                                     @"       ,b.UserName " +
                                     @"	      ,b.Email " +
                                     @"  FROM CP_QueriesAndRequests_Departments a  " +
                                     @"  INNER JOIN AspNetUsers b ON a.DepartmentAdminID = b.Id";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Departments DepartmentsObj = new Departments();
                            DepartmentsObj.DepartmentID = int.Parse(Reader["DepartmentID"].ToString());
                            DepartmentsObj.DepartmentCode = Reader["DepartmentCode"].ToString();
                            DepartmentsObj.DepartmentName = Reader["DepartmentName"].ToString();
                            DepartmentsObj.DepartmentDescription = Reader["DepartmentDescription"].ToString();
                            DepartmentsObj.DepartmentAdminUsername = Reader["UserName"].ToString();
                            DepartmentsObj.DepartmentAdminEmail = Reader["Email"].ToString();

                            lstDepartments.Add(DepartmentsObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetDepartments] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(lstDepartments);
        }
        #endregion GetDepartments

        #region  UpdateQueryAndComplaint
        /// <summary></summary>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("UpdateQueryAndComplaint")]
        public async Task<int> UpdateQueryAndComplaint([FromHeader, Required] string Username, [FromHeader, Required] string Reason, [FromHeader, Required] string DepartmentID, [FromHeader, Required] string Status, [FromHeader, Required] string ReferenceNumber)
        {
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int res = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesAndComplaints_UpdateQueryComplaint", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("DepartmentID", DepartmentID);
                    cmd.Parameters.AddWithValue("Reason", Reason);
                    cmd.Parameters.AddWithValue("Status", Status);
                    cmd.Parameters.AddWithValue("ReferenceNumber", ReferenceNumber);
                    cmd.Parameters.AddWithValue("UserID", Username);

                    connection.Open();

                    res = cmd.ExecuteNonQuery();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [ UpdateQueryAndComplaint] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                throw ex;
            }

            return await Task.FromResult(res);
        }
        #endregion UpdateQueryAndComplaint

        #region GetUserByReferenceID
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserByReferenceID")]
        public async Task<string> GetUserByReferenceID([FromHeader, Required] string ReferenceID)
        {
            ReferenceID = ReferenceID ?? throw new NullReferenceException("The ReferenceID parameter is required");

            string User = null;

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT C.Email " +
                                     @" FROM CP_QueriesAndRequests_Requests A LEFT JOIN CP_QueriesAndRequests_Departments B ON B.DepartmentID = A.DepartmentID " +
                                     @" LEFT JOIN dbo.AspNetUsers C ON C.Id = B.DepartmentAdminID " +
                                     $" WHERE A.RequestID = {ReferenceID} ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            User = Reader["Email"].ToString();
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetUserByReferenceID] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(User);
        }
        #endregion GetUserByReferenceID

        #region UpdateFollowUpRequest
        /// <summary>This method is used to make a call to the back end API to update the follow up request.</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <param name="Username">The Username of the logged in user of the Citizen Portal.</param>
        /// <returns>An OkResult instance(Status 200) if successful.</returns>
        [HttpPost]
        [Route("UpdateFollowUpRequest")]
        public async Task<IActionResult> UpdateFollowUpRequest([FromHeader, Required] string RequestID, [FromHeader, Required] string Username)
        {
            RequestID = RequestID ?? throw new NullReferenceException("The RequestID is a required fields.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" UPDATE CP_QueriesAndRequests_Requests" +
                                     @" SET FollowUpRequest = 1 , " +
                                     @"     LastModifiedBy = @LastModifiedBy , " +
                                     @"     LastModifiedDate = GETDATE() " +
                                     @" WHERE RequestID = @RequestID";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("RequestID", RequestID);
                    cmd.Parameters.AddWithValue("LastModifiedBy", Username);

                    connection.Open();

                    int result = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [UpdateFollowUpRequest] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok();
        }
        #endregion UpdateFollowUpRequest

        #region GetQueriesComplaintsHistoryByRequestID
        /// <summary>This method is used to retrieve all the Queries and Complaints History by Request Id</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests_History table.</param>
        /// <returns>An OkResult instance(Status 200) if successful.</returns>
        [HttpPost]
        [Route("GetQueriesComplaintsHistoryByRequestID")]
        public async Task<IActionResult> GetQueriesComplaintsHistoryByRequestID([FromHeader, Required] string RequestID)
        {
            RequestID = RequestID ?? throw new NullReferenceException("The RequestID is a required fields.");

            List<UserQueriesAndComplaints> lstQueries = new List<UserQueriesAndComplaints>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetQueriesComplaintsHistoryByRequestID_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("RequestID", RequestID);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            UserQueriesAndComplaints Queries = new UserQueriesAndComplaints
                            {
                                ProgressStatus = Reader["ProgressStatus"].ToString(),
                                RequestedDate = Reader["RequestedDate"].ToString(),
                                Resolution = Reader["Resolution"].ToString()
                            };

                            lstQueries.Add(Queries);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetQueriesComplaintsHistoryByRequestID] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(lstQueries);
        }
        #endregion GetQueriesComplaintsHistoryByRequestID

        #region GetLast6MonthsQueriesAndComplaintsCount
        /// <summary>This stored procedure is used to retrieve last 6 months the Queries and Complaints count</summary>
        /// <returns>A list of the GetLast6MonthsQueriesAndComplaintsCount data.</returns>
        [HttpGet]
        [Route("GetLast6MonthsQueriesAndComplaintsCount")]
        public async Task<IActionResult> GetLast6MonthsQueriesAndComplaintsCount()
        {
            var results = new List<Dictionary<string, string>>();
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetLast6MonthsCount_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    connection.Open();
                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();
                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            var row = new Dictionary<string, string>();

                            for (int i = 0; i < Reader.FieldCount; i++)
                            {
                                string columnName = Reader.GetName(i);
                                object value = Reader.IsDBNull(i) ? "0" : Reader.GetValue(i);
                                row[columnName] = value.ToString();
                            }

                            results.Add(row);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetLast6MonthsQueriesAndComplaintsCount] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(results);
        }
        #endregion GetLast6MonthsQueriesAndComplaintsCount

        #region GetLast6MonthsQueriesAndComplaintsNotResolvedCount
        /// <summary>This stored procedure is used to retrieve last 6 months the Queries and Complaints count</summary>
        /// <returns>A list of the GetLast6MonthsQueriesAndComplaintsCount data.</returns>
        [HttpGet]
        [Route("GetLast6MonthsQueriesAndComplaintsNotResolvedCount")]
        public async Task<IActionResult> GetLast6MonthsQueriesAndComplaintsNotResolvedCount()
        {
            var results = new List<Dictionary<string, string>>();
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetLast6MonthsNotResolvedCount_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    connection.Open();
                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();
                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            var row = new Dictionary<string, string>();

                            for (int i = 0; i < Reader.FieldCount; i++)
                            {
                                string columnName = Reader.GetName(i);
                                object value = Reader.IsDBNull(i) ? "0" : Reader.GetValue(i);
                                row[columnName] = value.ToString();
                            }

                            results.Add(row);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetLast6MonthsQueriesAndComplaintsNotResolvedCount] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(results);
        }
        #endregion GetLast6MonthsQueriesAndComplaintsNotResolvedCount

        #region GetAllCountCustomerTypeWise
        /// <summary>This stored procedure is used to retrieve all queries & complaints count customer type wise</summary>
        /// <returns>A list of the GetAllCountCustomerTypeWise data.</returns>
        [HttpGet]
        [Route("GetAllCountCustomerTypeWise")]
        public async Task<IActionResult> GetAllCountCustomerTypeWise()
        {
            var results = new List<CustomerTypeModel>();
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetAllCountCustomerTypeWise_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    connection.Open();
                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();
                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            var row = new CustomerTypeModel
                            {
                                CustomerType = Reader["CustomerType"].ToString(),
                                ProgressStatus = Reader["ProgressStatus"].ToString(),
                                Cnt = int.Parse(Reader["Cnt"].ToString())
                            };

                            results.Add(row);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAllCountCustomerTypeWise] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(results);
        }
        #endregion GetAllCountCustomerTypeWise

        #region GetAllCountCustomerTypeWiseAndRequestTypeWise
        /// <summary>This stored procedure is used to retrieve all queries & complaints count customer type wise and request type wise</summary>
        /// <returns>A list of the GetAllCountCustomerTypeWiseAndRequestTypeWise data.</returns>
        [HttpGet]
        [Route("GetAllCountCustomerTypeWiseAndRequestTypeWise")]
        public async Task<IActionResult> GetAllCountCustomerTypeWiseAndRequestTypeWise()
        {
            var results = new List<CustomerTypeAndRequestTypeModel>();
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetAllCountCustomerTypeWiseAndRequestTypeWise_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    connection.Open();
                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();
                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            var row = new CustomerTypeAndRequestTypeModel
                            {
                                CustomerType = Reader["CustomerType"].ToString(),
                                ProgressStatus = Reader["ProgressStatus"].ToString(),
								Cnt = int.Parse(Reader["Cnt"].ToString()),
								RequestType = Reader["RequestType"].ToString()
                            };

                            results.Add(row);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAllCountCustomerTypeWiseAndRequestTypeWise] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(results);
        }
        #endregion GetAllCountCustomerTypeWiseAndRequestTypeWise

        #region GetAllCountCustomerTypeWiseAndDepartmentWise
        /// <summary>This stored procedure is used to retrieve all queries & complaints count customer type wise and department wise</summary>
        /// <returns>A list of the GetAllCountCustomerTypeWiseAndDepartmentWise data.</returns>
        [HttpGet]
        [Route("GetAllCountCustomerTypeWiseAndDepartmentWise")]
        public async Task<IActionResult> GetAllCountCustomerTypeWiseAndDepartmentWise()
        {
            var results = new List<CustomerTypeAndDepartmentModel>();
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("QueriesComplaints_GetAllCountCustomerTypeWiseAndDepartmentWise_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    connection.Open();
                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();
                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            var row = new CustomerTypeAndDepartmentModel
                            {
                                CustomerType = Reader["CustomerType"].ToString(),
                                ProgressStatus = Reader["ProgressStatus"].ToString(),
								Cnt = int.Parse(Reader["Cnt"].ToString()),
								DepartmentName = Reader["DepartmentName"].ToString()
                            };

                            results.Add(row);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAllCountCustomerTypeWiseAndDepartmentWise] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(results);
        }
        #endregion GetAllCountCustomerTypeWiseAndDepartmentWise

        #endregion API Calls
    }
}
