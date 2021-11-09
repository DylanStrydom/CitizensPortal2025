using CitizenPortal.Data;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CitizenPortal.Controllers
{
    [Authorize]
    public class Accounts : Controller
    {
        #region Declarations
        private readonly ILogger<Accounts> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        #endregion Declarations

        #region Constructor
        public Accounts(ILogger<Accounts> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig, IWebHostEnvironment env)
        {
            _logger = logger;
            _userManager = userManager;
            _configuration = iConfig;
            _hostingEnvironment = env;
        }
        #endregion Constructor

        #region Accounts

        #region AddAccounts
        /// <summary>This method is used for the initial loading of the Add Account page</summary>
        /// <returns>The initial view of the Add Accounts page </returns>
        [HttpGet]
        public async Task<IActionResult> AddAccounts()
        {
            var user = await _userManager.GetUserAsync(User);

            AddAccountViewModel Model = new AddAccountViewModel()
            {
                IDPassportNumberIndividual = user.ID_PassportNumber
            };

            ViewBag.Flow = "Add Accounts";

            return View(Model);
        }

        /// <summary>The Post back method used to lookup an account based on the information received from the user</summary>
        /// <param name="Model">This is the view model of the Add Account page used to control the data within the page</param>
        /// <returns>A list of accounts found based on the parameters provided.</returns>
        [HttpPost]
        public async Task<IActionResult> AddAccounts(AddAccountViewModel Model)
        {
            var Validate = await ValidateAccountModel(Model);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {
                try
                {
                    var user = await _userManager.GetUserAsync(User);

                    var lstAvailableStatements = await GetAvailableStatements(Model.AccountNumberIndividual, Model.IDPassportNumberIndividual);
                    var lstLinkedAccounts = await GetLinkedAccounts(user.Id, Model.AccountNumberIndividual);

                    Model.lstAvailableStatements = (from x in lstAvailableStatements
                                                    join y in lstLinkedAccounts
                                                    on x.AccountID equals y.AccountID into Accounts
                                                    from z in Accounts.DefaultIfEmpty()
                                                        //where y.AccountID == null
                                                    select new AvailableStatements
                                                    {
                                                        AccountID = x.AccountID,
                                                        AccountNumber = x.AccountNumber,
                                                        PropertyID = x.PropertyID,
                                                        Name = x.Name,
                                                        Address = x.Address,
                                                        LocationAddress = x.LocationAddress,
                                                        SGNumber = x.SGNumber,
                                                        AccountStatus = x.AccountStatus,
                                                        OutstandingAmount = x.OutstandingAmount,
                                                        OldAccountCode = x.OldAccountCode,
                                                        AddName = x.AddName,
                                                        ContactDetails = x.ContactDetails,
                                                        AccountType = x.AccountType,
                                                        IsLinked = String.IsNullOrEmpty((z == null || z.AccountID == null ? "" : z.AccountID)) ? false : true
                                                    }).ToList();
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Method [AddAccounts(POST)] -- Controller [Accounts] --- Error : {ex.Message}");
                    ViewBag.Error = "An error occurred, please contact the system  administrator.";
                }
            }

            ViewBag.Flow = "AvailableAccounts";

            return View(Model);
        }

        /// <summary>This method is used to Validate the Users input from the Add Accounts Page.</summary>
        /// <param name="Model">The AddAccountViewModel Model taken as a parameter to be validated.</param>
        /// <returns>The Error Object containing the errors picked up by the rules set out in the method.</returns>
        public async Task<Error> ValidateAccountModel(AddAccountViewModel Model)
        {
            Error ErrorOBJ = new Error();

            //if(!String.IsNullOrEmpty(Model.AccountNumberCompany) && !String.IsNullOrEmpty(Model.AccountNumberIndividual))
            //{
            //    ErrorOBJ.ErrorDescription = "";

            //    return ErrorOBJ;
            //}

            if (!CommonMethods.CheckIfNumeric(Model.AccountNumberIndividual))
            {
                ErrorOBJ.ErrorDescription = "The Account Number field is required.";

                return ErrorOBJ;
            }

            if (String.IsNullOrEmpty(Model.IDPassportNumberIndividual))
            {
                ErrorOBJ.ErrorDescription = "The ID/Passport Number field is not identified,Please contact the system administrator.";

                return ErrorOBJ;
            }

            return ErrorOBJ;
        }

        #region API Calls
        /// <summary>This method is used to make a call GetStatementDetails API method .</summary>
        /// <param name="AccountNumber">This Parameter is the account number of the user to be used in the GetStatementDetails Api Method.</param>
        /// <param name="IDPassportNumber">This Parameter is the ID/Passport number of the user to be used in the GetStatementDetails Api Method.</param>
        /// <returns>A list of Available accounts based on parameters provided</returns>
        public async Task<List<AvailableStatements>> GetAvailableStatements(string AccountNumber, string IDPassportNumber)
        {
            List<AvailableStatements> availableStatements = new List<AvailableStatements>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Statement/GetStatementDetails");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountNumber", AccountNumber);
                request.AddHeader("IDPassportNumber", IDPassportNumber);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    availableStatements = JsonConvert.DeserializeObject<List<AvailableStatements>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [GetAvailableStatements] -- Controller [Accounts] --- Error : {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAvailableStatements] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(availableStatements);
        }

        /// <summary>This method is used to make a call GetLinkedAccounts API method .</summary>
        /// <param name="userID">This Parameter is the Logged in user of the system used in the GetLinkedAccounts Api Method.</param>
        /// <param name="AccountNumber">This Parameter is the Account Number retrieved from user of the system ,used in the GetLinkedAccounts Api Method.</param>
        /// <returns>A list of linked accounts based on parameters provided</returns>
        public async Task<List<LinkedAccounts>> GetLinkedAccounts(string userID, string AccountNumber)
        {
            List<LinkedAccounts> LinkedAccounts = new List<LinkedAccounts>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/Statement/GetLinkedAccounts");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserID", userID);
                request.AddHeader("AccountNumber", AccountNumber);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LinkedAccounts = JsonConvert.DeserializeObject<List<LinkedAccounts>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [GetLinkedAccounts] -- Controller [Accounts] --- Error : {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetLinkedAccounts] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(LinkedAccounts);
        }
        #endregion API Calls

        #endregion AddAccounts

        #region LinkAccount
        /// <summary>This method is used to link an Account to an User.</summary>
        /// <returns>A view displaying the result of the linking process</returns>
        [HttpPost]
        public async Task<IActionResult> LinkAccounts(AddAccountViewModel Model)
        {
            var user = await _userManager.GetUserAsync(User);

            string AccountID = Model.lstAvailableStatements.FirstOrDefault().AccountID;
            string AccountNumber = Model.lstAvailableStatements.FirstOrDefault().AccountNumber;
            string PropertyID = Model.lstAvailableStatements.FirstOrDefault().PropertyID;
            string Name = Model.lstAvailableStatements.FirstOrDefault().Name;
            string OldAccountCode = Model.lstAvailableStatements.FirstOrDefault().OldAccountCode;

            bool Result = await CreateAccountLink(user.Id, user.UserName, AccountID, AccountNumber, PropertyID, Name, OldAccountCode);

            ViewBag.Message = Result ? $"The account :{AccountNumber} has been successfully linked to your profile : {user.Email}" : $"The account :{AccountNumber} has been unsuccessfully linked to your profile:  {user.Email} ";
            ViewBag.Error = Result ? null : "Error";

            return View();
        }

        #region API Calls
        /// <summary>This method is used to make a call CreateAccountLink API method .</summary>
        /// <param name="UserID">This Parameter is the ID of the user to be used in the CreateAccountLink Api Method.</param>
        /// <param name="AccountNumber">This Parameter is the account number to be used in the CreateAccountLink Api Method.</param>
        /// <param name="Username">This Parameter is the Username of the user used in the CreateAccountLink Api Method.</param>
        /// <param name="AccountID">This Parameter is the AccountID of the user to be used in the CreateAccountLink Api Method.</param>
        /// <param name="PropertyID">This Parameter is the PropertyID to be used in the CreateAccountLink Api Method.</param>
        /// <param name="Name">This Parameter is the Name to be used in the CreateAccountLink Api Method.</param>
        /// <param name="OldAccountCode">This Parameter is the OldAccountCode to be used in the CreateAccountLink Api Method.</param>
        /// <returns>
        /// True  --  The Process has been completed successfully
        /// False --  The Process has been completed unsuccessfully
        /// </returns>
        public async Task<bool> CreateAccountLink(string UserID, string Username, string AccountID, string AccountNumber, string PropertyID, string Name, string OldAccountCode)
        {
            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Statement/CreateAccountLink");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserID", UserID);
                request.AddHeader("Username", Username);
                request.AddHeader("AccountID", AccountID);
                request.AddHeader("AccountNumber", AccountNumber);
                request.AddHeader("PropertyID", PropertyID);
                request.AddHeader("Name", Name);
                request.AddHeader("OldAccountCode", OldAccountCode);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (!response.IsSuccessful)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [CreateAccountLink] -- Controller [Accounts] --- Error : {response.ErrorMessage}");

                    return await Task.FromResult(false);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [CreateAccountLink] -- Controller [Accounts] --- Error : {ex.Message}");

                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }
        #endregion API Calls

        #endregion LinkAccount

        #endregion Accounts

        #region Statements

        #region AvailableStatements
        /// <summary>This method is used for the initial load of the AvailableStatements page </summary>
        /// <returns>A fully loaded page with required elements</returns>
        [HttpGet]
        public async Task<IActionResult> AvailableStatements()
        {
            var user = await _userManager.GetUserAsync(User);

            var lstAvailableAccounts = await GetAvailableAccounts(user.Id);

            var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
            ViewBag.AvailableAccountsddl = AvailableAccountsddl;
            ViewBag.Flow = "StatementsSelection";

            return View();
        }

        /// <summary>This method is used to allow the user to retrieve their available statements .</summary>
        /// <returns>A fully loaded page with all available statements.</returns>
        [HttpPost]
        public async Task<IActionResult> AvailableStatements(AvailableStatementsViewModel Model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!String.IsNullOrEmpty(Model.AccountNumber))
            {
                try
                {
                    var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                    var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                    ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                    Model.lstStatements = await GetAvailableAccountStatements(Model.AccountNumber);

                    var lstAccountData = await GetAccountInquiryInfo(Model.AccountNumber);

                    var Labels = lstAccountData.Select(x => x.ProcessingMonth).ToList();
                    var TotalBillAmt = lstAccountData.Select(x => x.TotalBillAmount).ToList();
                    var TotalPaidAmt = lstAccountData.Select(x => x.PaidAmount).ToList();

                    Model.LabelsBilling = JsonConvert.SerializeObject(Labels);
                    Model.LabelsBilling = Model.LabelsBilling.Replace('\\', ' ');
                    Model.TotalBillAmount = JsonConvert.SerializeObject(TotalBillAmt);
                    Model.PaidAmount = JsonConvert.SerializeObject(TotalPaidAmt);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [AvailableStatements(POST)] -- Controller [Accounts] --- Error : {ex.Message}");
                }

                ViewBag.Response = "TRUE";
            }
            else
            {
                ViewBag.Error = "Account Number not valid";

                try
                {
                    var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                    var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber }).ToList();

                    ViewBag.AvailableAccountsddl = AvailableAccountsddl;
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, Please contact system administrator.";

                    _logger.LogError($"Method [AvailableStatements(POST)] -- Controller [Accounts] --- Error : {ex.Message}");
                }
            }

            return View(Model);
        }

        #region API Calls
        /// <summary>This method is used to make a call GetAvailableLinkedAccounts API method .</summary>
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

                _logger.LogError($"Method [GetAvailableAccounts] -- Controller [Accounts] --- Error : {ex.Message}");

            }

            return await Task.FromResult(LinkedAccounts);
        }

        /// <summary>This method is used to make a call GetAvailableStatements API method .</summary>
        /// <param name="AccountID">This Parameter is the Account of to be used in the GetAvailableStatements Api Method.</param>
        /// <returns>Returns a list of available statements for an account </returns>
        public async Task<List<AvailableAccountStatements>> GetAvailableAccountStatements(string AccountID)
        {
            List<AvailableAccountStatements> AvailableStatements = new List<AvailableAccountStatements>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Statement/GetAvailableStatements");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountID", AccountID);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    AvailableStatements = JsonConvert.DeserializeObject<List<AvailableAccountStatements>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAvailableAccountStatements] -- Controller [Accounts] --- Error : {ex.Message}");

            }

            return await Task.FromResult(AvailableStatements);
        }

        /// <summary>This method is used to make a call GetAccountInquiryInformation API method .</summary>
        /// <param name="AccountID">This Parameter is the AccountID of the users linked Account.</param>
        /// <returns>A list of Account Billing Inquiry Data</returns>
        public async Task<List<AccountInquiryData>> GetAccountInquiryInfo(string AccountID)
        {
            List<AccountInquiryData> lstAccountInquiryData = new List<AccountInquiryData>();

            try
            {
                string ActiveFinYear = HttpContext.Session.GetString("ActiveFinYear");

                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Statement/GetAccountInquiryInformation");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountNumber", AccountID);
                request.AddHeader("FinYear", ActiveFinYear);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    lstAccountInquiryData = JsonConvert.DeserializeObject<List<AccountInquiryData>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAccountInquiryInfo] -- Controller [Accounts] --- Error : {ex.Message}");

            }

            return await Task.FromResult(lstAccountInquiryData);
        }
        #endregion API Calls

        #endregion AvailableStatements

        #region ViewStatementFile
        /// <summary></summary>
        /// <returns>/returns>
        [HttpGet]
        public async Task<IActionResult> ViewStatementFile()
        {
            var pathToTheFile = "";
            FileStream fileStream = null;

            try
            {
                //Model.FileData = System.IO.File.ReadAllBytes(@"C:\Roles Diagram.pdf");

                pathToTheFile = $"{_hostingEnvironment.WebRootPath}\\StatementFile\\Test.pdf";
                fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);
            }
            catch (Exception ex)
            {

            }

            return new FileStreamResult(fileStream, "application/pdf");
        }
        #endregion ViewStatementFile

        #region DownloadStatement
        /// <summary></summary>
        /// <returns>/returns>
        public async Task<IActionResult> DownloadStatement()
        {
            string pathToTheFile = $"{_hostingEnvironment.WebRootPath}\\StatementFile\\Test.pdf";
            byte[] file = System.IO.File.ReadAllBytes(pathToTheFile);

            FileInfo fileInfo = new FileInfo(pathToTheFile);

            string mimeType = CommonMethods.GetMimeType(fileInfo.Extension);

            return File(file, mimeType, "Test.pdf");
        }
        #endregion DownloadStatement

        #endregion Statements

        #region CaptureMeterReadings
        /// <summary>This method is used for the initial load of the CaptureMeterReadings page </summary>
        /// <returns>A fully loaded page with required elements</returns>
        [HttpGet]
        public async Task<IActionResult> CaptureMeterReadings()
        {
            CaptureMeterReadingsViewModel Model = new CaptureMeterReadingsViewModel();

            Model.ElectricityReading = "0.00";
            Model.WaterReading = "0.00";

            var user = await _userManager.GetUserAsync(User);

            var lstAvailableAccounts = await GetAvailableAccounts(user.Id);

            var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
            ViewBag.AvailableAccountsddl = AvailableAccountsddl;


            ViewBag.Flow = "CaptureMeterReadings";

            return View(Model);
        }

        /// <summary>This method is used for the post back made by the user wanting to capture meter readings </summary>
        /// <returns>A fully loaded page with required elements,work flow determined by processes undertaken within the method.</returns>
        [HttpPost]
        public async Task<IActionResult> CaptureMeterReadings(CaptureMeterReadingsViewModel Model)
        {
            var Validate = await ValidateMeterReading(Model);

            var user = await _userManager.GetUserAsync(User);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {
                try
                {
                    bool status = await LogMeterReadings(Model, user.UserName);

                    ViewBag.Flow = "Result";
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Method [CaptureMeterReadings(POST)] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
                }

            }
            else
            {
                var lstAvailableAccounts = await GetAvailableAccounts(user.Id);

                var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                ViewBag.Error = Validate.ErrorDescription;
                ViewBag.Flow = "CaptureMeterReadings";
            }

            return View(Model);
        }

        /// <summary>This method is used to validate the data bing inputted by the user.</summary>
        /// <param name="Model">This parameter is the view model used to collected data from the user inputted.</param>
        /// <returns>An Error objected:
        /// --If object is empty,it means all validation rules have passed.
        /// --If object is not empty,it means a validation rule has failed.
        /// </returns>
        public async Task<Error> ValidateMeterReading(CaptureMeterReadingsViewModel Model)
        {
            Error ErrorObj = new Error();

            try
            {
                if (String.IsNullOrEmpty(Model.AccountNumber))
                {
                    ErrorObj.ErrorDescription = "Please select an account before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (String.IsNullOrEmpty(Model.WaterReading))
                {
                    ErrorObj.ErrorDescription = "Please enter a value for the water reading field before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (!String.IsNullOrEmpty(Model.WaterReading) && !CommonMethods.CheckIfNumeric(Model.WaterReading))
                {
                    ErrorObj.ErrorDescription = "Please enter a numeric value for the water reading field before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (String.IsNullOrEmpty(Model.ElectricityReading))
                {
                    ErrorObj.ErrorDescription = "Please enter a value for the electricity reading field before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (!String.IsNullOrEmpty(Model.ElectricityReading) && !CommonMethods.CheckIfNumeric(Model.ElectricityReading))
                {
                    ErrorObj.ErrorDescription = "Please enter a numeric value for the electricity reading field before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [ValidateMeterReading] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ErrorObj);
        }

        #region API Calls
        /// <summary>This method is used to make a call to the back end API to create a meter reading entry into the database.</summary>
        /// <param name="Model">The CaptureMeterReadingsViewModel containing the relevant data to be created</param>
        /// <param name="UserID">This parameter is the userID of the logged in user.</param>
        /// <returns>
        /// The boolean value representing the outcome of the process:
        /// >TRUE = Successful
        /// >FALSE = Unsuccessful
        /// </returns>
        public async Task<bool> LogMeterReadings(CaptureMeterReadingsViewModel Model, string UserID)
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
                        client.DefaultRequestHeaders.Add("UserID", UserID);

                        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                        var result = await client.PostAsync("Statement/LogMeterReadingByUser", content);

                        if (result.IsSuccessStatusCode)
                        {
                            status = true;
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

                _logger.LogError($"Method [LogMeterReadings] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(status);
        }
        #endregion API Calls

        #endregion MeterReadings
    }
}