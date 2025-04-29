using CitizenPortal.Data;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.QueriesAndComplaints;
using CitizenPortal.Models.Statement;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Nancy;

using Newtonsoft.Json;

using RestSharp;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using static CitizenPortal.Controllers.Accounts;

namespace CitizenPortal.Controllers
{
    public class QueriesAndComplaints : Controller
    {
        #region Declarations
        private readonly ILogger<QueriesAndComplaints> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IEmailSender _emailSender;
        #endregion Declarations

        #region Constructor
        public QueriesAndComplaints(ILogger<QueriesAndComplaints> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig, IWebHostEnvironment env, IEmailSender emailSender)
        {
            _logger = logger;
            _userManager = userManager;
            _configuration = iConfig;
            _hostingEnvironment = env;
            _emailSender = emailSender;
        }
        #endregion Constructor

        #region QueriesAndComplaints

        #region LogRequest
        /// <summary>This method is used for the initial load of the LogRequest page.</summary>
        /// <returns>A fully loaded view with all required elements</returns>
        [HttpGet]
        public async Task<IActionResult> LogRequest()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var lstAvailableAccounts = await GetAvailableAccounts(user.Id);

                var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                ViewBag.AvailableAccountsddl = AvailableAccountsddl;
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex;
            }

            ViewBag.Flow = "LogRequest";

            return View();
        }

        /// <summary>This method is used to save the query or complaint made by the user
        /// This page contains Viewbags that control the certain work flow:
        /// -- Viewbag.Flow(Result) -- indicates that we will show the outcome of the requested log made.
        /// -- Viewbag.Flow(LogRequest) -- indicates that we will show the log request page.
        /// </summary>
        /// <param name="Model">LogRequestViewModel is used to facilitate the log request work flow and data .</param>
        /// <param name="file">IFormFile instance used to collect the files uploaded by the user .</param>
        /// <returns>A success or Error message</returns>
        [HttpPost]
        public async Task<IActionResult> LogRequest(LogRequestViewModel Model, List<IFormFile> file)
        {
            var Validate = await ValidateLogRequest(Model);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {
                var user = await _userManager.GetUserAsync(User);

                int requestID = 0;
                try
                {
                    if (Model.CustomerType == "Account Holder")
                    {

                        Model.Email = user.Email;
                        Model.ID_PassportNumber = user.ID_PassportNumber;
                        Model.Name_Surname = user.Name + " " + user.Surname;
                        Model.MobileNumber = user.MobileNumber;

                        requestID = await CreateLogRequestAccountHolder(Model);

                        if (requestID == 0)
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";
                        }

                        ViewBag.RequestID = requestID;
                        ViewBag.Flow = "Result";

                    }
                    else if (Model.CustomerType == "Non-Account Holder")
                    {
                        requestID = await CreateLogRequestNonAccountHolder(Model, user.Email);

                        if (requestID == 0)
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";
                        }

                        ViewBag.Flow = "Result";
                    }

                    if (requestID > 0)
                    {
                        var Files = await SaveFiles(file, requestID);
                    }

                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex;
                    ViewBag.Flow = "Result";
                }
            }
            else
            {
                ViewBag.Error = Validate.ErrorDescription;
                ViewBag.Flow = "Result";
            }

            return View();
        }

        /// <summary>This method is used to validate the data bing inputted by the user.</summary>
        /// <param #name="Model">This parameter is the view model used to collected data from the user inputted.</param>
        /// <returns>An Error objected:
        /// --If object is empty,it means all validation rules have passed.
        /// --If object is not empty,it means a validation rule has failed.
        /// </returns>
        public async Task<Error> ValidateLogRequest(LogRequestViewModel Model)
        {
            Error ErrorObj = new Error();

            try
            {
                if (Model.CustomerType == "Account Holder")
                {
                    if (String.IsNullOrEmpty(Model.AccountNumber))
                    {
                        ErrorObj.ErrorDescription = "Please select an account before clicking on the Submit button.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (Model.CommunicationPreference == "Email" && String.IsNullOrEmpty(Model.SelectedCommunicationPreference))
                    {
                        ErrorObj.ErrorDescription = "The Email field is required, please enter an email address.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (Model.CommunicationPreference == "Mobile Number" && String.IsNullOrEmpty(Model.SelectedCommunicationPreference))
                    {
                        ErrorObj.ErrorDescription = "The Mobile Number field is required, please enter a mobile number.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (Model.CommunicationPreference == "Mobile Number" && !CommonMethods.CheckIfNumeric(Model.SelectedCommunicationPreference))
                    {
                        ErrorObj.ErrorDescription = "The Mobile Number field requires a numeric value.";

                        return await Task.FromResult(ErrorObj);
                    }

                }
                else if (Model.CustomerType == "Non-Account Holder")
                {
                    if (String.IsNullOrEmpty(Model.Name_Surname))
                    {
                        ErrorObj.ErrorDescription = "The Name and Surname field is required, please enter your name and surname.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (String.IsNullOrEmpty(Model.ID_PassportNumber))
                    {
                        ErrorObj.ErrorDescription = "The ID/Passport field is required, please enter your ID/Passport number.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (!CommonMethods.CheckIfNumeric(Model.ID_PassportNumber))
                    {
                        ErrorObj.ErrorDescription = "The ID/Passport field requires a numeric value.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (String.IsNullOrEmpty(Model.MobileNumber))
                    {
                        ErrorObj.ErrorDescription = "The Mobile Number field is required, please enter your mobile number.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (!CommonMethods.CheckIfNumeric(Model.MobileNumber))
                    {
                        ErrorObj.ErrorDescription = "The Mobile Number field requires a numeric value.";

                        return await Task.FromResult(ErrorObj);
                    }

                    if (String.IsNullOrEmpty(Model.Email))
                    {
                        ErrorObj.ErrorDescription = "The Email Address field is required, please enter your email address.";

                        return await Task.FromResult(ErrorObj);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [ValidateLogRequest] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ErrorObj);
        }

        /// <summary>This method is used to save the files uploaded by the user.</summary>
        /// <param name="File">IFormFile instance used to collect the files uploaded by the user .</param>
        ///<param name="requestID">The ID of the entry of the complaint/Query inserted into the DB</param>
        /// <returns>An Error objected:
        /// --If object is empty,it means the files have been uploaded successfully.
        /// --If object is not empty,it means the files have been uploaded unsuccessfully.
        /// </returns>
        public async Task<Error> SaveFiles(List<IFormFile> File, int requestID)
        {
            Error ErrorObj = new Error();

            try
            {
                foreach (var formFile in File)
                {
                    if (formFile.Length > 0)
                    {
                        string FileName = formFile.FileName;
                        await using var memoryStream = new MemoryStream();
                        await formFile.CopyToAsync(memoryStream);
                        var Data = memoryStream.ToArray();
                        var FileMimeType = CommonMethods.GetMimeType(Path.GetExtension(FileName));
                        QueriesAndComplaintFile FileObj = new QueriesAndComplaintFile
                        {
                            FileData = Data,
                            FileName = FileName,
                            FileMimeType = CommonMethods.GetMimeType(Path.GetExtension(FileName)),
                            RequestID = requestID
                        };

                        var CreateDbEntry = await SaveLogRequestFiles(FileObj);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";
                ErrorObj.ErrorDescription = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";

                _logger.LogError($"Method [SaveFiles] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ErrorObj);
        }

        #region API Calls
        /// <summary>This method is used to make a call CreateAccountLink API method .</summary>
        /// <param name="UserID">This Parameter is the ID of the user to be used in the CreateAccountLink Api Method.</param>
        /// <returns> A list of linked accounts based on the parameters provided</returns>
        public async Task<List<LinkedAccounts>> GetAvailableAccounts(string UserID)
        {
            List<LinkedAccounts> LinkedAccounts = new List<LinkedAccounts>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                var client = new RestClient($"{ApiUrl}/Statement/GetAvailableLinkedAccounts");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserID", UserID);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LinkedAccounts = JsonConvert.DeserializeObject<List<LinkedAccounts>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAvailableAccounts] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(LinkedAccounts);
        }

        /// <summary>This method is used to make a call to the back end API to create a log request for an account holder.</summary>
        /// <param name="Model">The LogRequestViewModel containing the relevant data to be created</param>
        /// <returns>The RequestID of the newly inserted record.</returns>
        public async Task<int> CreateLogRequestAccountHolder(LogRequestViewModel Model)
        {
            int RequestID = 0;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                using (var httpClientHandler = new HttpClientHandler())
                {
                    httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                    using (var client = new HttpClient(httpClientHandler))
                    {
                        var options = new JsonSerializerOptions { WriteIndented = true };
                        string jsonString = System.Text.Json.JsonSerializer.Serialize(Model, options);

                        client.BaseAddress = new Uri($"{ApiUrl}/");
                        client.DefaultRequestHeaders.Add("ApiKey", ApiKey);

                        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                        var result = await client.PostAsync("QueriesAndComplaints/CreateLogRequestAccountHolder", content);

                        if (result.IsSuccessStatusCode)
                        {
                            RequestID = JsonConvert.DeserializeObject<RequestedId>(result.Content.ReadAsStringAsync().Result).ID;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [CreateLogRequestAccountHolder] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(RequestID);
        }

        /// <summary>This method is used to make a call to the back end API to create a log request for a non account holder.</summary>
        /// <param name="Model">The LogRequestViewModel containing the relevant data to be created</param>
        /// <param name="Username">This parameter is the username of the logged in user.</param>
        /// <returns>The RequestID of the newly inserted record.</returns>
        public async Task<int> CreateLogRequestNonAccountHolder(LogRequestViewModel Model, string Username)
        {
            int RequestID = 0;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                using (var httpClientHandler = new HttpClientHandler())
                {
                    httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                    using (var client = new HttpClient(httpClientHandler))
                    {
                        var options = new JsonSerializerOptions { WriteIndented = true };
                        string jsonString = System.Text.Json.JsonSerializer.Serialize(Model, options);

                        client.BaseAddress = new Uri($"{ApiUrl}/");
                        client.DefaultRequestHeaders.Add("ApiKey", ApiKey);
                        client.DefaultRequestHeaders.Add("Username", Username);

                        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                        var result = await client.PostAsync("QueriesAndComplaints/CreateLogRequestNonAccountHolder", content);

                        if (result.IsSuccessStatusCode)
                        {
                            RequestID = JsonConvert.DeserializeObject<RequestedId>(result.Content.ReadAsStringAsync().Result).ID;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [CreateLogRequestNonAccountHolder] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(RequestID);
        }
        #endregion API Calls

        #endregion LogRequest

        #region TrackQueriesAndComplaints
        /// <summary>This method is used for users to track their queries and complaints</summary>
        /// <returns>  A List of queries logged by the user</returns>
        [HttpGet]
        public async Task<IActionResult> TrackQueriesAndComplaints()
        {
            TrackQueriesAndComplaintsViewModel Model = new TrackQueriesAndComplaintsViewModel();
            try
            {
                var user = await _userManager.GetUserAsync(User);

                Model.lstQueries = await GetQueriesAndComplaints(user.UserName);

            }
            catch (Exception ex)
            {
                ViewBag.Error = ex;
            }

            return View(Model);
        }

        [HttpPost]
        public async Task<JsonResult> FollowUpRequest(string RequestID)
        {
            var output = await UpdateFollowUpRequest(RequestID);

            return Json(output);
        }

        #region API Calls
        /// <summary>This method is used to make a call GetQueriesAndComplaints API method .</summary>
        /// <param name="Username">This Parameter is the name of the user to be used in the GetQueriesAndComplaints Api Method.</param>
        /// <returns> A list of queries made by the user provided</returns>
        public async Task<List<UserQueriesAndComplaints>> GetQueriesAndComplaints(string Username)
        {
            List<UserQueriesAndComplaints> LstqueriesAndComplaints = new List<UserQueriesAndComplaints>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetQueriesAndComplaints");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("Username", Username);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LstqueriesAndComplaints = JsonConvert.DeserializeObject<List<UserQueriesAndComplaints>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetQueriesAndComplaints] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(LstqueriesAndComplaints);
        }

        /// <summary>This method is used to make an api call to the CreateLogRequestFiles api method,to create an entry into the db.</summary>
        ///<param name="RequestID">The ID of the entry of the complaint/Query inserted into the DB</param>
        ///<param name="FileName"></param>
        ///<param name="FileType"></param>
        ///<param name="FilePath"></param>
        /// <returns>A boolean value:
        /// True -- Process has succeeded
        /// false-- Process has failed
        /// </returns>
        public async Task<bool> SaveLogRequestFiles(QueriesAndComplaintFile Model)
        {
            bool status = false;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                using (var httpClientHandler = new HttpClientHandler())
                {
                    httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                    using (var client = new HttpClient(httpClientHandler))
                    {
                        var options = new JsonSerializerOptions { WriteIndented = true };
                        string jsonString = System.Text.Json.JsonSerializer.Serialize(Model, options);

                        client.BaseAddress = new Uri($"{ApiUrl}/");
                        client.DefaultRequestHeaders.Add("ApiKey", ApiKey);

                        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                        var result = await client.PostAsync("QueriesAndComplaints/CreateLogRequestFiles", content);

                        if (result.IsSuccessStatusCode)
                        {
                            status = true;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";

                _logger.LogError($"Method [SaveLogRequestFiles] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(status);
        }

        /// <summary>This method is used to make a call to the back end API to update the follow up request.</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <returns>A boolean value:
        /// True -- Process has succeeded
        /// false-- Process has failed
        /// </returns>
        public async Task<bool> UpdateFollowUpRequest(string RequestID)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/UpdateFollowUpRequest");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("RequestID", RequestID);
                request.AddHeader("Username", user.UserName);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (!response.IsSuccessful)
                {
                    ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";
                    return await Task.FromResult(false);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";

                _logger.LogError($"Method [UpdateFollowUpRequest] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }
        #endregion API Calls

        #endregion TrackQueriesAndComplaints

        #region Dashboard
        /// <summary></summary>
        /// <returns></returns>
        [Authorize(Roles = "Clark,Administrator")]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            QueriesDashboardViewModel Model = new QueriesDashboardViewModel();
            var dep = await GetDepartments();
            var defaultDepartment = new List<Departments>
            {
                new Departments {
                    DepartmentName = "Select",
                    DepartmentID = null
                }
            };

            defaultDepartment.AddRange(dep);
            var DepartmentsDDL = defaultDepartment.Select(x => new { x.DepartmentName, x.DepartmentID }).ToList();
            ViewBag.DepartmentsDDL = DepartmentsDDL;

            Model.lstQueries = await GetAllQueriesAndComplaints();

            return View(Model);
        }

        /// <summary></summary>
        /// <returns></returns> 
        [HttpPost]
        public async Task<IActionResult> Dashboard(QueriesDashboardViewModel Model, IFormCollection colForm)
        {
            if (!String.IsNullOrEmpty(colForm["BtnAction"]))
            {
                int Res = await UpdateQueryComplaint(Model.Reason, Model.DepartmentID, Model.Status, Model.ReferenceNumber);

                if (Res > 0)
                {
                    var Email = await GetUserByReferenceID(Model.ReferenceNumber);
                    if (!String.IsNullOrEmpty(Email))
                    {
                        await _emailSender.SendEmailAsync(
                                      Email,
                                      $"Queries and Complaints - Reference Number : {Model.ReferenceNumber}",
                                      $"Dear Department Administrator </br> Query,Complaint with Reference number : {Model.ReferenceNumber} is in status : {Model.Status}.Please give Attention.");
                    }

                    ViewBag.Success = $"The Query/Complaint with Reference number : <span class=\"reference-ticket\">{Model.ReferenceNumber}</span> has been successfully updated";
                }
            }

            var dep = await GetDepartments();
            var defaultDepartment = new List<Departments>
            {
                new Departments {
                    DepartmentName = "Select",
                    DepartmentID = null
                }
            };

            defaultDepartment.AddRange(dep);
            var DepartmentsDDL = defaultDepartment.Select(x => new { x.DepartmentName, x.DepartmentID }).ToList();
            ViewBag.DepartmentsDDL = DepartmentsDDL;

            Model.lstQueries = await GetAllQueriesAndComplaints();

            return View(Model);
        }

        [HttpGet]
        public async Task<JsonResult> GetQueriesComplaintsHistory(string RequestID)
        {
            var lstQueriesAndComplaintsHistory = await GetQueriesComplaintsHistoryByRequestID(RequestID);
            var sb = new StringBuilder();
            if (lstQueriesAndComplaintsHistory != null && lstQueriesAndComplaintsHistory.Any())
            {
                foreach (var item in lstQueriesAndComplaintsHistory)
                {
                    sb.Append("<div class=\"tracking-step\">");
                    sb.Append($"<div class=\"step-title\">{item.ProgressStatus}</div>");
                    sb.Append($"<div class=\"step-date\">{item.RequestedDate}</div>");
                    sb.Append($"<div class=\"step-status\">{item.Resolution}</div>");
                    sb.Append("</div>");
                }
            }
            else
            {
				sb.Append("<div class=\"tracking-step\">");
				sb.Append($"<div class=\"step-title\">History does not exist</div>");
				sb.Append($"<div class=\"step-date\"></div>");
				sb.Append($"<div class=\"step-status\"></div>");
				sb.Append("</div>");
            }

            return Json(sb.ToString());
        }

        #region API Calls
        public async Task<List<Departments>> GetDepartments()
        {
            List<Departments> DepartmentsObj = new List<Departments>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetDepartments");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    DepartmentsObj = JsonConvert.DeserializeObject<List<Departments>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetDepartments] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(DepartmentsObj);
        }

        public async Task<string> GetUserByReferenceID(string ReferenceNumber)
        {
            string Email = null;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetUserByReferenceID");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("ReferenceID", ReferenceNumber);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    Email = JsonConvert.DeserializeObject<string>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetDepartments] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(Email);
        }

        /// <summary>This method is used to make a call GetAllQueriesAndComplaints API method .</summary>
        /// <returns> A list of queries made by the all users.</returns>
        public async Task<List<UserQueriesAndComplaints>> GetAllQueriesAndComplaints()
        {
            List<UserQueriesAndComplaints> LstqueriesAndComplaints = new List<UserQueriesAndComplaints>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var user = await _userManager.GetUserAsync(User);

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetAllQueriesAndComplaints");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserId", user.Id);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LstqueriesAndComplaints = JsonConvert.DeserializeObject<List<UserQueriesAndComplaints>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAllQueriesAndComplaints] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(LstqueriesAndComplaints);
        }

        /// <summary>This method is used to make a call to the back end API to update the query status to IN PROGRESS.</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <returns>A boolean value:
        /// True -- Process has succeeded
        /// false-- Process has failed
        /// </returns>
        public async Task<bool> UpdateStatusToInProgress(string RequestID)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/UpdateQueryAndComplaintStatusToInProgress");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("RequestID", RequestID);
                request.AddHeader("Username", user.UserName);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (!response.IsSuccessful)
                {
                    ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";
                    return await Task.FromResult(false);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";

                _logger.LogError($"Method [UpdateStatusToInProgress] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }

        /// <summary>This method is used to make a call to the back end API to update the query status to RESOLVED.</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests table.</param>
        /// <returns>A boolean value:
        /// True -- Process has succeeded
        /// false-- Process has failed
        /// </returns>
        public async Task<bool> UpdateStatusToResolved(string RequestID)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/UpdateQueryAndComplaintStatusToResolved");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("RequestID", RequestID);
                request.AddHeader("Username", user.UserName);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (!response.IsSuccessful)
                {
                    ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";
                    return await Task.FromResult(false);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";

                _logger.LogError($"Method [UpdateStatusToResolved] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }

        /// <summary></summary>
        public async Task<int> UpdateQueryComplaint(string Reason, string DepartmentID, string Status, string ReferenceNumber)
        {
            int Result = 0;
            try
            {
                var user = await _userManager.GetUserAsync(User);

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/UpdateQueryAndComplaint");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("Username", user.UserName);
                request.AddHeader("Reason", Reason);
                request.AddHeader("DepartmentID", DepartmentID);
                request.AddHeader("Status", Status);
                request.AddHeader("ReferenceNumber", ReferenceNumber);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (!response.IsSuccessful)
                {
                    ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";
                    return await Task.FromResult(0);
                }
                else
                {
                    Result = JsonConvert.DeserializeObject<int>(result);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorUpdate = "Your request has not been processed, please contact the system administrator.";

                _logger.LogError($"Method [UpdateQueryComplaint] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

                return await Task.FromResult(0);
            }

            return await Task.FromResult(Result);
        }

        /// <summary>This method is used to retrieve all the Queries and Complaints History by Request Id</summary>
        /// <param name="RequestID">The RequestID of the entry in the CP_QueriesAndRequests_Requests_History table.</param>
        /// <returns>A boolean value:
        /// True -- Process has succeeded
        /// false-- Process has failed
        /// </returns>
        public async Task<List<UserQueriesAndComplaints>> GetQueriesComplaintsHistoryByRequestID(string RequestID)
        {
            List<UserQueriesAndComplaints> lstQueriesAndComplaintsHistory = new List<UserQueriesAndComplaints>();

            try
            {
                var user = await _userManager.GetUserAsync(User);

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetQueriesComplaintsHistoryByRequestID");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("RequestID", RequestID);
                ////request.AddHeader("Username", user.UserName);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    lstQueriesAndComplaintsHistory = JsonConvert.DeserializeObject<List<UserQueriesAndComplaints>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetQueriesComplaintsHistoryByRequestID] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(lstQueriesAndComplaintsHistory);
        }
        #endregion API Calls

        #endregion Dashboard

        #region Report
        /// <summary></summary>
        /// <returns></returns>
        [Authorize(Roles = "Clark,Administrator")]
        [HttpGet]
        public async Task<IActionResult> Report()
        {
            ViewBag.Last6MonthsQueriesAndComplaintsCount = await GetLast6MonthsQueriesAndComplaintsCount();
            ViewBag.Last6MonthsQueriesAndComplaintsNotResolvedCount = await GetLast6MonthsQueriesAndComplaintsNotResolvedCount();

            return View();
        }

        #region API Calls
        
        public async Task<List<Dictionary<string, string>>> GetLast6MonthsQueriesAndComplaintsCount()
        {
            List<Dictionary<string, string>> last6MonthsQueriesAndComplaintsCount = new List<Dictionary<string, string>>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetLast6MonthsQueriesAndComplaintsCount");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    last6MonthsQueriesAndComplaintsCount = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetLast6MonthsQueriesAndComplaintsCount] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(last6MonthsQueriesAndComplaintsCount);
        }

        public async Task<List<Dictionary<string, string>>> GetLast6MonthsQueriesAndComplaintsNotResolvedCount()
        {
            List<Dictionary<string, string>> last6MonthsQueriesAndComplaintsCount = new List<Dictionary<string, string>>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/QueriesAndComplaints/GetLast6MonthsQueriesAndComplaintsNotResolvedCount");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    last6MonthsQueriesAndComplaintsCount = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetLast6MonthsQueriesAndComplaintsNotResolvedCount] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(last6MonthsQueriesAndComplaintsCount);
        }

        #endregion API Calls

        #endregion Report

        #endregion QueriesAndComplaints
    }
}
