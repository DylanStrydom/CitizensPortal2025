using CitizenPortal.Data;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;
using CitizenPortal.SSRS;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Nancy.Json;

using Newtonsoft.Json;

using ReportExecutionService;

using RestSharp;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;

namespace CitizenPortal.Controllers
{
    public class Accounts : Controller
    {
        #region Declarations
        private readonly ILogger<Accounts> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private IHttpContextAccessor _httpContextAccessor;
        #endregion Declarations

        #region Constructor
        public Accounts(ILogger<Accounts> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _userManager = userManager;
            _configuration = iConfig;
            _hostingEnvironment = env;
            _httpContextAccessor = httpContextAccessor;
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
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetStatementDetails");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountNumber", AccountNumber);
                request.AddHeader("IDPassportNumber", IDPassportNumber);
                request.AddHeader("UserMunicipality", strUserMunicipality);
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
            string AccountNumber = Get("AccountNumberAS");
            string PaymentRedirect = Get("PaymentRedirect");
            string PaymentProgress = Get("PaymentProgress");

            _logger.LogError($"AccountNumber : {AccountNumber}");
            _logger.LogError($"Payment Redirect : {PaymentRedirect}");
            _logger.LogError($"Payment Progress : {PaymentProgress}");

            if (!string.IsNullOrEmpty(PaymentRedirect))
            {
                AvailableStatementsViewModel Model = new AvailableStatementsViewModel();
                try
                {
                    Model.AccountNumber = AccountNumber;
                    HttpContext.Session.SetString("UserMunicipality", user.MunicipalityName);
                    _logger.LogError($"User ID : {user.Id}");
                    var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                    var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                    ViewBag.AvailableAccountsddl = AvailableAccountsddl;
                    Model.lstStatements = await GetAvailableAccountStatements(Model.AccountNumber);
                    HttpContext.Session.SetString("ActiveFinYear", await GetSettings("ActiveFinYear"));
                    Model.lstDetailedTransactions = await GetDetailedTransactionList(Model.AccountNumber);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [AvailableStatements(GET)] -- Controller [Accounts] --- Error : {ex.Message}");
                }

                ViewBag.Response = "TRUE";

                if (PaymentProgress == "SUCCESS")
                {
                    ViewBag.PaymentSuccessResponse = $"Payment Request on account {AccountNumber} was successful.";
                }
                else
                {
                    ViewBag.PaymentErrorResponse = $"Payment Request on account {Model.AccountNumber} was unsuccessful.";
                }

                Remove("PaymentRedirect");
                Remove("PaymentProgress");
                Remove("AccountNumberAS");

                return View(Model);
            }
            else
            {
                var lstAvailableAccounts = await GetAvailableAccounts(user.Id);

                var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                ViewBag.AvailableAccountsddl = AvailableAccountsddl;
                ViewBag.Flow = "StatementsSelection";
            }

            return View();
        }

        /// <summary>This method is used to allow the user to retrieve their available statements .</summary>
        /// <returns>A fully loaded page with all available statements.</returns>
        [HttpPost]
        public async Task<IActionResult> AvailableStatements(AvailableStatementsViewModel Model, IFormCollection colForm)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!String.IsNullOrEmpty(colForm["BtnPayment"]))
            {
                try
                {
                    PaymentViewModel VM = new PaymentViewModel();
                    Set("AccountNumberAS", Model.AccountNumber, 30);
                    string notifyUrl = _configuration.GetSection("Utilipay").GetSection("AccountNotifyUrl").Value,
                    retrunUrl = _configuration.GetSection("Utilipay").GetSection("AccountReturnUrl").Value;
                    _logger.LogError($"Set AccountNumberAS Account Controller: " + Model.AccountNumber);
                    VM.ValueCollection = WebPayment_Call(await PayGate_AccountPaymentInsertAsync(Model), notifyUrl, retrunUrl);
                    VM._Url = _configuration.GetSection("Utilipay").GetSection("PayGate_PayHostUrl").Value;

                    return View("PayAccount", VM);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error Btnpayment: {ex.Message}");
                    try
                    {
                        var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                        var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                        ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                        Model.lstStatements = await GetAvailableAccountStatements(Model.AccountNumber);
                        Model.lstDetailedTransactions = await GetDetailedTransactionList(Model.AccountNumber);
                    }
                    catch (Exception exc)
                    {
                        ViewBag.Error = "An error occurred while processing your request. Please try again.";

                        _logger.LogError($"Method [AvailableStatements(POST) - BtnPayment] -- Controller [Accounts] --- Error : {exc.Message}");
                    }

                    ViewBag.Response = "TRUE";
                    ViewBag.PaymentErrorResponse = $"Payment Request on account {Model.AccountNumber} was unsuccessful.";

                    return View(Model);
                }
            }
            else
            {
                if (!String.IsNullOrEmpty(Model.AccountNumber))
                {
                    try
                    {
                        var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                        var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                        ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                        Model.lstStatements = await GetAvailableAccountStatements(Model.AccountNumber);
                        Model.lstDetailedTransactions = await GetDetailedTransactionList(Model.AccountNumber);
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

                    _logger.LogInformation($"Method [GetAvailableAccounts] -- Controller [Accounts] --- Information : {response.IsSuccessful}");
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
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetAvailableStatements");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountID", AccountID);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    AvailableStatements = JsonConvert.DeserializeObject<List<AvailableAccountStatements>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogInformation($"Method [GetAvailableAccountStatements] -- Controller [Accounts] --- Information : {response.IsSuccessful}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetAvailableAccountStatements] -- Controller [Accounts] --- Error : {ex.Message}");

            }

            return await Task.FromResult(AvailableStatements);
        }

        /// <summary>This method is used to make a call GetDetailedTransactionListData API method .</summary>
        /// <param name="AccountID">This Parameter is the AccountID of the users linked Account.</param>
        /// <returns>A list of Detailed Transaction Data</returns>
        public async Task<List<DetailedTransactions>> GetDetailedTransactionList(string AccountID)
        {
            List<DetailedTransactions> lstDetailedTransactions = new List<DetailedTransactions>();

            try
            {
                string ActiveFinYear = HttpContext.Session.GetString("ActiveFinYear");
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetDetailedTransactionListData");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountNumber", AccountID);
                request.AddHeader("FinYear", ActiveFinYear);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    lstDetailedTransactions = JsonConvert.DeserializeObject<List<DetailedTransactions>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogInformation($"Method [GetDetailedTransactionList] -- Controller [Accounts] --- Information : {response.IsSuccessful}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetDetailedTransactionList] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(lstDetailedTransactions);
        }

        /// <summary>This method is used insert the transaction about to be process into the CP_AccountPayment table.</summary>
        /// <returns>An OkResult instance(Status 200)</returns>
        public async Task<int> SavePaymentDetails(AccountPayment Model)
        {
            int ID = 0;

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

                        var result = await client.PostAsync("Statement/SavePaymentDetails", content);

                        if (result.IsSuccessStatusCode)
                        {
                            ID = int.Parse(JsonConvert.DeserializeObject<string>(result.Content.ReadAsStringAsync().Result));
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";

                            _logger.LogInformation($"Method [SavePaymentDetails] -- Controller [Accounts] --- Information : {result.IsSuccessStatusCode}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [SavePaymentDetails] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ID);
        }

        /// <summary>This method is used insert the transaction about to be process into the CP_PayGateAccountPayments table.</summary>
        /// <returns>An OkResult instance(Status 200)</returns>
        public async Task<bool> SavePayGatePaymentDetails(PayGateTransactions_AccountPayments Model)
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
                        _logger.LogError($"Json string : {jsonString}");
                        var result = await client.PostAsync("Statement/SavePayGatePaymentDetails", content);

                        if (result.IsSuccessStatusCode)
                        {
                            status = true;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";
                            _logger.LogError($"SavePayGatePaymentDetails {result}");
                            _logger.LogError($"SavePayGatePaymentDetails {result.StatusCode}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [SavePayGatePaymentDetails] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(status);
        }

        /// <summary>This method is used to make a call GetPaymentDetails API method .</summary>
        /// <param name="TransactionID">This Parameter is the ID of the transaction to be used in the CreateAccountLink Api Method.</param>
        /// <returns> A AccountPayment Model result set based on the parameters provided</returns>
        public async Task<AccountPayment> GetPaymentDetails(string TransactionID)
        {
            AccountPayment AccountPaymentObj = new AccountPayment();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Statement/GetPaymentDetails");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("TransactionID", TransactionID);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    AccountPaymentObj = JsonConvert.DeserializeObject<AccountPayment>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogInformation($"Method [GetPaymentDetails] -- Controller [Accounts] --- Information : {response.IsSuccessful}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetPaymentDetails] -- Controller [Accounts] --- Error : {ex.Message}");

            }

            return await Task.FromResult(AccountPaymentObj);
        }

        public async Task<MunicipalityDetails> GetMunicipalityDetails()
        {
            MunicipalityDetails MunicipalityDetailsObj = new MunicipalityDetails();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetMunicipalityDetails");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    MunicipalityDetailsObj = JsonConvert.DeserializeObject<MunicipalityDetails>(result);
                }
                else
                {
                    _logger.LogError($"Method [GetMunicipalityDetails] -- Controller [Accounts] --- Error : : {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetMunicipalityDetails] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(MunicipalityDetailsObj);
        }

        public async Task<AccountStatementsGeneralSettings> GetAccountStatementsGeneralSettings(string MunicipalityID)
        {
            AccountStatementsGeneralSettings AccountStatementsGeneralSettingsObj = new AccountStatementsGeneralSettings();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetAccountStatementsGeneralSettings");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("MunicipalityID", MunicipalityID);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    AccountStatementsGeneralSettingsObj = JsonConvert.DeserializeObject<AccountStatementsGeneralSettings>(result);
                }
                else
                {
                    _logger.LogError($"Method [GetAccountStatementsGeneralSettings] -- Controller [Accounts] --- Error :  {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAccountStatementsGeneralSettings] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(AccountStatementsGeneralSettingsObj);
        }

        public async Task<List<Const_BillingTemplate_sys>> GetBillingTemplateSys()
        {
            List<Const_BillingTemplate_sys> LstBilling = new List<Const_BillingTemplate_sys>();
            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetBillingTemplateSys");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LstBilling = JsonConvert.DeserializeObject<List<Const_BillingTemplate_sys>>(result);
                }
                else
                {
                    _logger.LogError($"Method [GetBillingTemplateSys] -- Controller [Accounts] --- Error : : {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetBillingTemplateSys] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(LstBilling);
        }

        public async Task<string> GetFinYearByBillPeriod(string BillPeriod)
        {
            string Result = null;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetFinYearByBillPeriod");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("BillPeriodID", BillPeriod);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    Result = (result);
                }
                else
                {
                    _logger.LogError($"Method [GetFinYearByBillPeriod] -- Controller [Accounts] --- Error :  {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetFinYearByBillPeriod] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(Result);
        }

        public async Task<string> GetSettings(string KeyName)
        {
            string Result = null;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetSetting");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("KeyName", KeyName);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    Result = JsonConvert.DeserializeObject<string>(result);
                }
                else
                {
                    _logger.LogError($"Method [GetSettings] -- Controller [Accounts] --- Error :  {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetSettings] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(Result);
        }
        #endregion API Calls

        #region UtiliPayment
        public NameValueCollection WebPayment_Call(WebPayment_Parameters Params, string notifyUrl, string returnUrl)
        {
            var _url = _configuration.GetSection("Utilipay").GetSection("PayGate_PayHostUrl").Value;
            var _action = "";

            //ServicePointManager.Expect100Continue = true;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            //    | SecurityProtocolType.Tls11
            //    | SecurityProtocolType.Tls12
            //    | SecurityProtocolType.Ssl3;

            XmlDocument soapEnvelopeXml = CreateSoapEnvelope(Params, notifyUrl, returnUrl);
            HttpWebRequest webRequest = CreateWebRequest(_url, _action);
            InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

            IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);
            asyncResult.AsyncWaitHandle.WaitOne();

            string soapResult;
            using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
            {
                using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                {
                    soapResult = rd.ReadToEnd();
                }

                var PaygateId = Get_Param(soapResult, "PAYGATE_ID");
                var Pay_Request_Id = Get_Param(soapResult, "PAY_REQUEST_ID");
                var Reference = Get_Param(soapResult, "REFERENCE");
                var Checksum = Get_Param(soapResult, "CHECKSUM");

                NameValueCollection nvc = new NameValueCollection();
                nvc.Add("PAYGATE_ID", PaygateId);
                nvc.Add("PAY_REQUEST_ID", Pay_Request_Id);
                nvc.Add("REFERENCE", Reference);
                nvc.Add("CHECKSUM", Checksum);

                return nvc;
            }
        }

        #region InsertSoapEnvelopeIntoWebRequest
        private static void InsertSoapEnvelopeIntoWebRequest(XmlDocument soapEnvelopeXml, HttpWebRequest webRequest)
        {
            using (Stream stream = webRequest.GetRequestStream())
            {
                soapEnvelopeXml.Save(stream);
            }
        }
        #endregion InsertSoapEnvelopeIntoWebRequest

        #region CreateWebRequest
        private static HttpWebRequest CreateWebRequest(string url, string action)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Headers.Add("SOAPAction", action);
            webRequest.ContentType = "text/xml;charset=\"utf-8\"";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";
            return webRequest;
        }
        #endregion CreateWebRequest

        #region CreateSoapEnvelope
        private XmlDocument CreateSoapEnvelope(WebPayment_Parameters Params, string notifyUrl, string retrunUrl)
        {
            string PayGateId = _configuration.GetSection("Utilipay").GetSection("PayGateId").Value,
                Password = _configuration.GetSection("Utilipay").GetSection("Password").Value;
            //notifyUrl = ConfigurationManager.AppSettings["NotifyUrl"],
            //retrunUrl = ConfigurationManager.AppSettings["ReturnUrl"];

            string DateTime = Params.TransactionDate.ToString("yyyy-MM-dd");
            DateTime = DateTime + "T" + Params.TransactionDate.ToString("HH:mm:ss");
            double convertedAmount = (Params.amount * 100);

            XmlDocument soapEnvelopeDocument = new XmlDocument();

            StringBuilder sb = new StringBuilder();
            sb.Append("<SOAP-ENV:Envelope xmlns:SOAP-ENV='http://schemas.xmlsoap.org/soap/envelope/'>");
            sb.Append("<SOAP-ENV:Header/>");
            sb.Append("<SOAP-ENV:Body>");
            sb.Append("<SinglePaymentRequest xmlns='http://www.paygate.co.za/PayHOST'>");
            sb.Append("<WebPaymentRequest>");
            sb.Append("<Account>");
            sb.Append("<PayGateId>" + PayGateId + "</PayGateId>");
            sb.Append("<Password>" + Password + "</Password>");
            sb.Append("</Account>");
            sb.Append("<Customer>");
            sb.Append("<Title>" + Params.title + "</Title>");
            sb.Append("<FirstName>" + Params.firstname + "</FirstName>");
            sb.Append("<LastName>" + Params.lastname + "</LastName>");
            sb.Append("<Email>" + Params.emailAddress + "</Email>");
            sb.Append("</Customer>");
            sb.Append("<Redirect>");
            sb.Append("<NotifyUrl>" + notifyUrl + "</NotifyUrl>");
            sb.Append("<ReturnUrl>" + retrunUrl + "</ReturnUrl>");
            sb.Append("</Redirect>");
            sb.Append("<Order>");
            sb.Append("<MerchantOrderId>" + Params.merchantOrderId + "</MerchantOrderId>");
            sb.Append("<Currency>" + Params.currency + "</Currency>");
            sb.Append("<Amount>" + convertedAmount + "</Amount>");
            sb.Append("<TransactionDate>" + DateTime + "</TransactionDate>");
            sb.Append("<BillingDetails>");
            sb.Append("<Customer>");
            sb.Append("<Title></Title>");
            sb.Append("<FirstName>" + Params.firstname + "</FirstName>");
            sb.Append("<LastName>" + Params.lastname + "</LastName>");
            sb.Append("<Email>" + Params.emailAddress + "</Email>");
            sb.Append("</Customer>");
            sb.Append("<Address>");
            sb.Append("<Country>" + Params.country + "</Country>");
            sb.Append("</Address>");
            sb.Append("</BillingDetails>");
            sb.Append("</Order>");
            sb.Append("</WebPaymentRequest>");
            sb.Append("</SinglePaymentRequest>");
            sb.Append("</SOAP-ENV:Body>");
            sb.Append("</SOAP-ENV:Envelope>");



            //sb.Append("<SOAP-ENV:Envelope xmlns:SOAP-ENV='http://schemas.xmlsoap.org/soap/envelope/'>");
            //sb.Append("<SOAP-ENV:Header/>");
            //sb.Append("<SOAP-ENV:Body>");
            //sb.Append("<SinglePaymentRequest xmlns='http://www.paygate.co.za/PayHOST'>");
            //sb.Append("<WebPaymentRequest>");
            //sb.Append("<Account>");
            //sb.Append("<PayGateId>10011072130</PayGateId>");
            //sb.Append("<Password>test</Password>");
            //sb.Append("</Account>");
            //sb.Append("<Customer>");
            //sb.Append("<Title>Mr</Title>");
            //sb.Append("<FirstName>Joe</FirstName>");
            //sb.Append("<LastName>Soap</LastName>");
            //sb.Append("<Email>joe@soap.com</Email>");
            //sb.Append("</Customer>");
            //sb.Append("<Redirect>");
            //sb.Append("<NotifyUrl>" + notifyUrl + "</NotifyUrl>");
            //sb.Append("<ReturnUrl>" + retrunUrl + "</ReturnUrl>");
            //sb.Append("</Redirect>");
            //sb.Append("<Order>");
            //sb.Append("<MerchantOrderId>INV101</MerchantOrderId>");
            //sb.Append("<Currency>ZAR</Currency>");
            //sb.Append("<Amount>100</Amount>");
            //sb.Append("<TransactionDate>2018-01-01T12:00:00</TransactionDate>");
            //sb.Append("<BillingDetails>");
            //sb.Append("<Customer>");
            //sb.Append("<Title>Mr</Title>");
            //sb.Append("<FirstName>Joe</FirstName>");
            //sb.Append("<LastName>Soap</LastName>");
            //sb.Append("<Email>joe@soap.com</Email>");
            //sb.Append("</Customer>");
            //sb.Append("<Address>");
            //sb.Append("<Country>ZAF</Country>");
            //sb.Append("</Address>");
            //sb.Append("</BillingDetails>");
            //sb.Append("</Order>");
            //sb.Append("</WebPaymentRequest>");
            //sb.Append("</SinglePaymentRequest>");
            //sb.Append("</SOAP-ENV:Body>");
            //sb.Append("</SOAP-ENV:Envelope>");


            soapEnvelopeDocument.LoadXml(sb.ToString());

            return soapEnvelopeDocument;
        }

        private XmlDocument CreateSoapEnvelope(PayGate_FollowUpRequest_Parameters Params)
        {
            string PayGateId = _configuration.GetSection("Utilipay").GetSection("PayGateId").Value,
                Password = _configuration.GetSection("Utilipay").GetSection("Password").Value;

            XmlDocument soapEnvelopeDocument = new XmlDocument();
            StringBuilder sb = new StringBuilder();

            sb.Append("<SOAP-ENV:Envelope xmlns:SOAP-ENV='http://schemas.xmlsoap.org/soap/envelope/'>");
            sb.Append("<SOAP-ENV:Header/>");
            sb.Append("<SOAP-ENV:Body>");
            sb.Append("<SingleFollowUpRequest xmlns='http://www.paygate.co.za/PayHOST'>");
            sb.Append("<QueryRequest>");
            sb.Append("<Account>");
            sb.Append("<PayGateId>" + PayGateId + "</PayGateId>");
            sb.Append("<Password>" + Password + "</Password>");
            sb.Append("</Account>");
            sb.Append("<PayRequestId>" + Params.PayRequestId.ToString() + "</PayRequestId>");
            sb.Append("</QueryRequest>");
            sb.Append("</SingleFollowUpRequest>");
            sb.Append("</SOAP-ENV:Body>");
            sb.Append("</SOAP-ENV:Envelope>");

            soapEnvelopeDocument.LoadXml(sb.ToString());

            return soapEnvelopeDocument;
        }
        #endregion CreateSoapEnvelope

        #region Get_Param
        private static string Get_Param(string XML, string Param)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(XML);
            var items = doc.GetElementsByTagName("ns2:" + Param);

            if (items.Count >= 1)
                return items[0].InnerText;
            else
            {
                var keyItems = doc.GetElementsByTagName("ns2:key");

                if (keyItems.Count >= 1)
                {

                    XML = XML.Replace("<ns2:UrlParams><ns2:key>", "|");
                    string[] split = XML.Split('|');

                    foreach (string line in split)
                    {
                        if (line.Contains(Param))
                        {
                            string temp = line.Substring(line.IndexOf("<ns2:value>") + 11).TrimStart();
                            temp = temp.Substring(0, temp.IndexOf("</ns2:value>"));
                            return temp;
                        }
                    }
                }
            }
            return null;
        }
        #endregion Get_Param

        #region Get_Param_Response
        public static string Get_Param_Response(string XML, string Param)
        {
            string[] st = XML.Split('&');

            foreach (string item in st)
            {
                string[] idata = item.Split('=');

                if (Param == idata[0])
                    return idata[1];
            }
            return null;
        }
        #endregion Get_Param_Response

        #region PayGate_AccountPaymentInsert
        public async Task<WebPayment_Parameters> PayGate_AccountPaymentInsertAsync(AvailableStatementsViewModel model)
        {
            try
            {
                DateTime PayGate_TransactionDate = DateTime.Now;

                //Insert to DB
                AccountPayment aPayment = new AccountPayment();
                aPayment.ReferenceNumber = model.AccountPaymentViewModelsObj.Reference;
                aPayment.Municipality = ""; //model.Municipality;
                aPayment.AccountNumber = model.AccountNumber;
                aPayment.VATNumber = "";//model.VATNumber;
                aPayment.Emailaddress = model.AccountPaymentViewModelsObj.EmailAddress;
                aPayment.TenderedAmount = model.AccountPaymentViewModelsObj.Amount;
                aPayment.Date = PayGate_TransactionDate;

                int ID = await SavePaymentDetails(aPayment);
                //Invoke Payment
                WebPayment_Parameters scp = new WebPayment_Parameters()
                {
                    title = "",
                    firstname = model.AccountPaymentViewModelsObj.Reference,
                    lastname = "",
                    emailAddress = model.AccountPaymentViewModelsObj.EmailAddress,
                    merchantOrderId = ID,
                    currency = "ZAR",
                    amount = model.AccountPaymentViewModelsObj.Amount,
                    TransactionDate = DateTime.Now,
                    country = "ZAF",
                };

                return scp;
            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion PayGate_AccountPaymentInsert

        #region PayGate_FollowUpRequest_Call
        public PayGate_FollowUpRequest_Response PayGate_FollowUpRequest_Call(PayGate_FollowUpRequest_Parameters Params)
        {
            var _url = _configuration.GetSection("Utilipay").GetSection("PayGate_PayHostUrl").Value;
            var _action = "";

            //ServicePointManager.Expect100Continue = true;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
            //    | SecurityProtocolType.Tls11
            //    | SecurityProtocolType.Tls12
            //    | SecurityProtocolType.Ssl3;

            XmlDocument soapEnvelopeXml = CreateSoapEnvelope(Params);
            HttpWebRequest webRequest = CreateWebRequest(_url, _action);
            InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

            IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);
            asyncResult.AsyncWaitHandle.WaitOne();

            string soapResult;
            using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
            {
                using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                {
                    soapResult = rd.ReadToEnd();

                    var transactionId = Get_Param(soapResult, "TransactionId");
                    var reference = Get_Param(soapResult, "Reference");
                    var acquirerCode = Get_Param(soapResult, "AcquirerCode");
                    var statusName = Get_Param(soapResult, "StatusName");
                    var authCode = Get_Param(soapResult, "AuthCode");
                    var payRequestId = Get_Param(soapResult, "PayRequestId");
                    var transactionStatusCode = Get_Param(soapResult, "TransactionStatusCode");
                    var transactionStatusDescription = Get_Param(soapResult, "TransactionStatusDescription");
                    var resultCode = Get_Param(soapResult, "ResultCode");
                    var resultDescription = Get_Param(soapResult, "ResultDescription");
                    var currency = Get_Param(soapResult, "Currency");
                    var amount = Get_Param(soapResult, "Amount");
                    var riskIndicator = Get_Param(soapResult, "RiskIndicator");
                    var paymentType = Get_Param(soapResult, "Method");
                    var detail = Get_Param(soapResult, "Detail");
                    var dateTime = Get_Param(soapResult, "DateTime");
                    var transactionType = Get_Param(soapResult, "TransactionType");

                    PayGate_PaymentType payGatePT = new PayGate_PaymentType()
                    {
                        Method = Get_Param(soapResult, "Method"),
                        Detail = Get_Param(soapResult, "Detail"),
                    };

                    PayGate_FollowUpRequest_Response payGateResponse = new PayGate_FollowUpRequest_Response()
                    {
                        TransactionId = int.Parse(transactionId),
                        Reference = int.Parse(reference),
                        AcquirerCode = acquirerCode,
                        StatusName = statusName,
                        AuthCode = authCode,
                        PayRequestId = Guid.Parse(payRequestId),
                        TransactionStatusCode = int.Parse(transactionStatusCode),
                        TransactionStatusDescription = transactionStatusDescription,
                        ResultCode = int.Parse(resultCode),
                        ResultDescription = resultDescription,
                        Currency = currency,
                        Amount = double.Parse(amount),
                        RiskIndicator = riskIndicator,
                        PaymentType = payGatePT,
                        DateTime = DateTime.Parse(dateTime),
                        TransactionType = transactionType
                    };

                    return payGateResponse;
                }
            }
        }
        #endregion PayGate_FollowUpRequest_Call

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
                catch (Exception ex)
                {
                    return "An Error occurred, Please try again";
                }
            }
        }
        #endregion GetAPIToken

        #region PostToSwitch
        private async Task<AccountPaymentResponse> PostToSwitch(AccountPayment accountPayment)
        {
            var securityToken = await GetAPIToken();
            var distributorId = _configuration.GetSection("DistributorId").Value;
            var productTypeId = _configuration.GetSection("ProductTypeId").Value;
            var Data = new
            {
                distributorId = distributorId,
                productTypeId = productTypeId,
                referenceNo = accountPayment.ReferenceNumber,
                parameter1 = accountPayment.ReferenceNumber,
                parameter2 = "",
                paymentMethod = "Cash",
                amount = accountPayment.TenderedAmount,
            };

            string jsonData = JsonConvert.SerializeObject(Data);

            var client = new RestClient("http://utiliswitch-dev-api.azurewebsites.net/api/product/purchase");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", "Bearer " + securityToken);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", jsonData, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);

            return new JavaScriptSerializer().Deserialize<AccountPaymentResponse>(response.Content);
        }
        #endregion PostToSwitch

        #region Check_Lunh
        private static bool Check_Lunh(string checkNo)
        {
            return checkNo.All(char.IsDigit) && checkNo.Reverse()
            .Select(c => c - 48)
            .Select((thisNum, i) => i % 2 == 0
            ? thisNum
            : ((thisNum *= 2) > 9 ? thisNum - 9 : thisNum)
            ).Sum() % 10 == 0;
        }

        #endregion Check_Lunh

        #region AccountLookup
        [HttpGet]
        public async Task<JsonResult> AccountLookup(string referenceNumber, string Amount)
        {
            AccountLookupResponse accountLookupResponse = new AccountLookupResponse();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/Common/AccountLookup");
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("referenceNumber", referenceNumber);
                request.AddHeader("amount", Amount);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    accountLookupResponse = JsonConvert.DeserializeObject<AccountLookupResponse>(result);
                }
                else
                {
                    _logger.LogError($"Method [AccountLookup] -- Controller [Accounts] --- Error : {response.ErrorMessage}");
                    Response.StatusCode = (int)System.Net.HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "An error occurred please contact system administrator." });
                }
            }
            catch (Exception Ex)
            {
                _logger.LogError($"Method [AccountLookup] -- Controller [Accounts] --- Error : {Ex.Message}");

                Response.StatusCode = (int)System.Net.HttpStatusCode.BadRequest;
                return Json(new { errorMessage = "An error occurred please contact system administrator." });
            }

            return Json(new AccountLookupResponse()
            {
                ReferenceNo = accountLookupResponse.ReferenceNo,
                extReferenceNo = accountLookupResponse.extReferenceNo,
                entity = accountLookupResponse.entity,
                convenienceFee = accountLookupResponse.convenienceFee,
                productName = accountLookupResponse.productName,
                parameter1 = accountLookupResponse.parameter1,
                parameter2 = accountLookupResponse.parameter2,
                error = accountLookupResponse.error,
                receipt = accountLookupResponse.receipt,
                dateTime = accountLookupResponse.dateTime,
            });
        }
        #endregion AccountLookup

        #region AccountReturn
        [HttpPost]
        public async Task<ActionResult> AccountReturn()
        {
            string AccountNumber;
            try
            {
                var response = Request;

                if (response.Body != null)
                {
                    using (var receiveStream = response.Body)
                    {
                        using (var readStream = new StreamReader(receiveStream, Encoding.UTF8))
                        {
                            var data = await readStream.ReadToEndAsync();
                            _logger.LogError($"Data : {data}");
                            Guid requestId = Guid.Parse(Get_Param_Response(data, "PAY_REQUEST_ID"));
                            int TransactionStatus = int.Parse(Get_Param_Response(data, "TRANSACTION_STATUS"));
                            var Checksum = Get_Param_Response(data, "CHECKSUM");

                            PayGate_FollowUpRequest_Parameters fur = new PayGate_FollowUpRequest_Parameters()
                            {
                                PayRequestId = requestId,
                            };

                            var PayGate_Response = PayGate_FollowUpRequest_Call(fur);
                            AccountPayment p = await GetPaymentDetails(PayGate_Response.Reference.ToString());
                            PayGateTransactions_AccountPayments pgt = new PayGateTransactions_AccountPayments();
                            pgt.AccountPaymentId = PayGate_Response.Reference;
                            pgt.PayGateTransactionId = PayGate_Response.TransactionId;
                            pgt.PayGateRequestId = PayGate_Response.PayRequestId;
                            pgt.TransactionStatus = TransactionStatus;
                            pgt.Checksum = Checksum;
                            pgt.Reference = PayGate_Response.Reference;
                            pgt.AcquirerCode = PayGate_Response.AcquirerCode;
                            pgt.StatusName = PayGate_Response.StatusName;
                            pgt.AuthCode = PayGate_Response.AuthCode;
                            pgt.TransactionStatusCode = PayGate_Response.TransactionStatusCode;
                            pgt.TransactionStatusDescription = PayGate_Response.TransactionStatusDescription;
                            pgt.ResultCode = PayGate_Response.ResultCode;
                            pgt.ResultDescription = PayGate_Response.ResultDescription;
                            pgt.Currency = PayGate_Response.Currency;
                            pgt.Amount = PayGate_Response.Amount;
                            pgt.RiskIndicator = PayGate_Response.RiskIndicator;
                            pgt.Method = PayGate_Response.PaymentType.Method;
                            pgt.Detail = PayGate_Response.PaymentType.Detail;
                            pgt.DateTime = PayGate_Response.DateTime;
                            pgt.TransactionType = PayGate_Response.TransactionType;
                            pgt.TransactionEmailAddress = p.Emailaddress;

                            _logger.LogInformation($"Method [AccountReturn] -- Controller [Accounts] --- Information : {PayGate_Response.Amount}");

                            bool status = await SavePayGatePaymentDetails(pgt);
                            AccountNumber = p.AccountNumber;
                            if (TransactionStatus == 1)
                            {
                                var swData = await PostToSwitch(p);
                                var receipt = new JavaScriptSerializer().Deserialize<AccountPaymentReceipt>(swData.receipt);
                                Set("AccountNumberAS", AccountNumber, 30);
                                Set("PaymentProgress", "SUCCESS", 30);
                            }
                            else
                            {
                                Set("AccountNumberAS", AccountNumber, 30);
                                Set("PaymentProgress", "FAIL", 30);
                            }

                            Set("PaymentRedirect", "TRUE", 30);
                            return RedirectToAction("AvailableStatements");
                        }
                    }
                }
                else
                {
                    _logger.LogError($"Empty HttpRequest");
                    AccountNumber = Get("AccountNumberAS");
                    AccountNumber = !string.IsNullOrEmpty(AccountNumber) ? AccountNumber : "-1";
                    Set("AccountNumberAS", AccountNumber, 30);
                    Set("PaymentProgress", "FAIL", 30);
                    Set("PaymentRedirect", "TRUE", 30);
                    return RedirectToAction("AvailableStatements");
                }
            }
            catch (Exception exc)
            {
                _logger.LogError($"Method [AccountReturn(POST)] -- Controller [Accounts] --- Error : {exc.Message}");
                AccountNumber = Get("AccountNumberAS");
                AccountNumber = !string.IsNullOrEmpty(AccountNumber) ? AccountNumber : "-1";
                Set("AccountNumberAS", AccountNumber, 30);
                Set("PaymentProgress", "FAIL", 30);
                Set("PaymentRedirect", "TRUE", 30);
            }

            return RedirectToAction("AvailableStatements");
        }
        #endregion AccountReturn

        #region Classes
        public class WebPayment_Parameters
        {
            public string title { get; set; }
            public string firstname { get; set; }
            public string lastname { get; set; }
            public string emailAddress { get; set; }
            public int merchantOrderId { get; set; }
            public string currency { get; set; }
            public double amount { get; set; }
            public DateTime TransactionDate { get; set; }
            public string country { get; set; }

        }

        public class PayGate_WebPayment_Response
        {
            public Guid PayRequestId { get; set; }
            public int TransactionStatus { get; set; }
            public string Checksum { get; set; }

        }

        public class PayGate_FollowUpRequest_Parameters
        {
            public Guid PayRequestId { get; set; }
        }

        public class PayGate_FollowUpRequest_Response
        {
            public int TransactionId { get; set; }
            //varchar 80
            public int Reference { get; set; }

            //varchar 80
            public string AcquirerCode { get; set; }
            public string StatusName { get; set; }

            //varchar 10
            public string AuthCode { get; set; }
            public Guid PayRequestId { get; set; }
            public int TransactionStatusCode { get; set; }

            //varchar 80
            public string TransactionStatusDescription { get; set; }
            public int ResultCode { get; set; }

            //varchar 80
            public string ResultDescription { get; set; }

            //char 3
            public string Currency { get; set; }
            public double Amount { get; set; }

            //char 2
            public string RiskIndicator { get; set; }
            public PayGate_PaymentType PaymentType { get; set; }
            public DateTime DateTime { get; set; }
            public string TransactionType { get; set; }
        }

        public class PayGate_PaymentType
        {
            //varchar 2
            public string Method { get; set; }

            //varchar 8
            public string Detail { get; set; }
        }

        public partial class AccountPayment
        {
            [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
            public AccountPayment()
            {
                this.PayGateTransactions_AccountPayments = new HashSet<PayGateTransactions_AccountPayments>();
            }

            public int Id { get; set; }
            public string ReferenceNumber { get; set; }
            public string AccountNumber { get; set; }
            public string VATNumber { get; set; }
            public string Municipality { get; set; }
            public string Emailaddress { get; set; }
            public Nullable<double> TenderedAmount { get; set; }
            public Nullable<System.DateTime> Date { get; set; }
            public bool IsPushedToSwitch { get; set; }
            public Nullable<System.DateTime> DatePushed { get; set; }

            [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
            public virtual ICollection<PayGateTransactions_AccountPayments> PayGateTransactions_AccountPayments { get; set; }
        }

        public partial class PayGateTransactions_AccountPayments
        {
            public int Id { get; set; }
            public int AccountPaymentId { get; set; }
            public int PayGateTransactionId { get; set; }
            public Nullable<System.Guid> PayGateRequestId { get; set; }
            public Nullable<int> TransactionStatus { get; set; }
            public string Checksum { get; set; }
            public Nullable<int> Reference { get; set; }
            public string AcquirerCode { get; set; }
            public string StatusName { get; set; }
            public string AuthCode { get; set; }
            public Nullable<int> TransactionStatusCode { get; set; }
            public string TransactionStatusDescription { get; set; }
            public Nullable<int> ResultCode { get; set; }
            public string ResultDescription { get; set; }
            public string Currency { get; set; }
            public Nullable<double> Amount { get; set; }
            public string RiskIndicator { get; set; }
            public string Method { get; set; }
            public string Detail { get; set; }
            public Nullable<System.DateTime> DateTime { get; set; }
            public string TransactionType { get; set; }
            public string TransactionEmailAddress { get; set; }

            public virtual AccountPayment AccountPayment { get; set; }
        }

        public class AccountPaymentResponse
        {
            public string ReferenceNo { get; set; }
            public string extReferenceNo { get; set; }
            public string entity { get; set; }
            public string productName { get; set; }
            public string parameter1 { get; set; }
            public string parameter2 { get; set; }
            public string error { get; set; }
            public string receipt { get; set; }
            public DateTime dateTime { get; set; }
        }

        public class AccountPaymentReceipt
        {
            public string municipality { get; set; }
            public string vatNo { get; set; }
            public string transactionID { get; set; }
            public string referenceNo { get; set; }
            public string accountNo { get; set; }
            public string amount { get; set; }
        }

        public class AccountLookupResponse
        {
            public string ReferenceNo { get; set; }
            public string extReferenceNo { get; set; }
            public string entity { get; set; }
            public string productName { get; set; }
            public string parameter1 { get; set; }
            public string parameter2 { get; set; }
            public double convenienceFee { get; set; }
            public string error { get; set; }
            public string receipt { get; set; }
            public DateTime dateTime { get; set; }
        }

        public class RequestedId
        {
            public int ID { get; set; }
        }
        #endregion Classes

        #endregion UtiliPayment

        #region GenerateStatement
        public async Task<byte[]> GenerateStatement(string AccountID, string PeriodID)
        {
            string SSRSUsername = await GetSettings("ReportUserId");
            string SSRSPassword = await GetSettings("ReportPassWord");
            string SSRSReportExecutionUrl = $"http://{await GetSettings("ReportDomain")}/ReportServer/ReportExecution2005.asmx?wsdl";
            string SSRSFolderPath = await GetSettings("ReportLocation");
            string ReportName = null;
            byte[] byteResults = null;

            try
            {
                var Municipality = await GetMunicipalityDetails();

                var objMunicConfig = await GetAccountStatementsGeneralSettings(Municipality.MunicipalityID.ToString());

                List<Const_BillingTemplate_sys> lstBillingTemplate = await GetBillingTemplateSys();

                Const_BillingTemplate_sys BillingTemplate = lstBillingTemplate.Where(x => x.BillingTemplate_ID == objMunicConfig.AccountStatement).FirstOrDefault();

                var finYear = HttpContext.Session.GetString("ActiveFinYear");

                var pagesPerFile = objMunicConfig.NumberOfStatementsPagePerFile.ToString(); //iConsbill.GetAccountStatementsGeneralSettings().NumberOfStatementsPagePerFile.ToString();

                ReportName = BillingTemplate.ReportFileName;

                var binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
                binding.MaxReceivedMessageSize = 10485760; //10MB limit

                //Create the execution service SOAP Client
                var rsExec = new ReportExecutionServiceSoapClient(binding, new EndpointAddress(SSRSReportExecutionUrl));

                //Setup access credentials.
                var clientCredentials = new NetworkCredential(SSRSUsername, SSRSPassword, ".");
                if (rsExec.ClientCredentials != null)
                {
                    rsExec.ClientCredentials.Windows.AllowedImpersonationLevel =
                        System.Security.Principal.TokenImpersonationLevel.Impersonation;
                    rsExec.ClientCredentials.Windows.ClientCredential = clientCredentials;
                }

                //This handles the problem of "Missing session identifier"
                rsExec.Endpoint.EndpointBehaviors.Add(new ReportingServicesEndpointBehavior());

                await rsExec.LoadReportAsync(null, SSRSFolderPath + ReportName, null);

                //TODO: determine parameters
                //Set the parameters asked for by the report

                if (BillingTemplate.ReportFileName == "BillingAccStmtGenericSinglePage")
                {
                    //ReportParameter[] rptParams = new ReportParameter[5];
                    //rptParams[0] = new ReportParameter("AccountId", AccountID);
                    //rptParams[1] = new ReportParameter("PeriodId", PeriodId);
                    //rptParams[2] = new ReportParameter("username", "admin admin");
                    //rptParams[3] = new ReportParameter("PrintLastPage", objMunicConfig.IsPrintMailerPage ? "1" : "0");
                    //rptParams[4] = new ReportParameter("MunicipalityId", "1");
                    //FileData = await Generate(new ReportViewer(), rptParams, BillingTemplate.ReportFileName, false, "BillingAccStmtGenericSinglePage", "", "", false, false);

                    ReportExecutionService.ParameterValue[] reportParam = new ReportExecutionService.ParameterValue[5];

                    reportParam[0] = new ReportExecutionService.ParameterValue();
                    reportParam[0].Name = "AccountId";
                    reportParam[0].Value = AccountID;
                    reportParam[1] = new ReportExecutionService.ParameterValue();
                    reportParam[1].Name = "PeriodId";
                    reportParam[1].Value = PeriodID;
                    reportParam[2] = new ReportExecutionService.ParameterValue();
                    reportParam[2].Name = "username";
                    reportParam[2].Value = "admin admin";
                    reportParam[3] = new ReportExecutionService.ParameterValue();
                    reportParam[3].Name = "PrintLastPage";
                    reportParam[3].Value = objMunicConfig.IsPrintMailerPage ? "1" : "0";
                    reportParam[4] = new ReportExecutionService.ParameterValue();
                    reportParam[4].Name = "MunicipalityId";
                    reportParam[4].Value = "1";

                    await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");
                }
                else if (BillingTemplate.ReportFileName == "BillingAccStmtGenericSinglePageFullAge")
                {
                    //ReportParameter[] rptParams = new ReportParameter[5];
                    //rptParams[0] = new ReportParameter("AccountId", AccountID);
                    //rptParams[1] = new ReportParameter("PeriodId", PeriodID);
                    //rptParams[2] = new ReportParameter("username", "admin admin");
                    //rptParams[3] = new ReportParameter("PrintLastPage", objMunicConfig.IsPrintMailerPage ? "1" : "0");
                    //rptParams[4] = new ReportParameter("MunicipalityId", "1");
                    //FileData = await Generate(new ReportViewer(), rptParams, BillingTemplate.ReportFileName, false, "BillingAccStmtGenericSinglePageFullAge", "", "", false, false);
                    ReportExecutionService.ParameterValue[] reportParam = new ReportExecutionService.ParameterValue[5];

                    reportParam[0] = new ReportExecutionService.ParameterValue();
                    reportParam[0].Name = "AccountId";
                    reportParam[0].Value = AccountID;
                    reportParam[1] = new ReportExecutionService.ParameterValue();
                    reportParam[1].Name = "PeriodId";
                    reportParam[1].Value = PeriodID;
                    reportParam[2] = new ReportExecutionService.ParameterValue();
                    reportParam[2].Name = "username";
                    reportParam[2].Value = "admin admin";
                    reportParam[3] = new ReportExecutionService.ParameterValue();
                    reportParam[3].Name = "PrintLastPage";
                    reportParam[3].Value = objMunicConfig.IsPrintMailerPage ? "1" : "0";
                    reportParam[4] = new ReportExecutionService.ParameterValue();
                    reportParam[4].Name = "MunicipalityId";
                    reportParam[4].Value = "1";

                    await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");
                }
                else if (BillingTemplate.ReportFileName == "SebataCondensedDetailAccountStatement")
                {
                    //ReportParameter[] rptParams = new ReportParameter[3];
                    //rptParams[0] = new ReportParameter("AccountId", AccountID);
                    //rptParams[1] = new ReportParameter("PeriodId", PeriodID);
                    //rptParams[2] = new ReportParameter("PrintLastPage", "1");
                    //FileData = await Generate(new ReportViewer(), rptParams, BillingTemplate.ReportFileName, false, "SebataCondensedDetailAccountStatement", "", "", false, false);
                    ReportExecutionService.ParameterValue[] reportParam = new ReportExecutionService.ParameterValue[3];

                    reportParam[0] = new ReportExecutionService.ParameterValue();
                    reportParam[0].Name = "AccountId";
                    reportParam[0].Value = AccountID;
                    reportParam[1] = new ReportExecutionService.ParameterValue();
                    reportParam[1].Name = "PeriodId";
                    reportParam[1].Value = PeriodID;
                    reportParam[2] = new ReportExecutionService.ParameterValue();
                    reportParam[2].Name = "PrintLastPage";
                    reportParam[2].Value = "1";

                    await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");
                }
                else
                {
                    string reportFinYear = await GetFinYearByBillPeriod(PeriodID);
                    //ReportParameter[] rptParams = new ReportParameter[4];
                    //rptParams[0] = new ReportParameter("AccountId", AccountID);
                    //rptParams[1] = new ReportParameter("PeriodId", PeriodID);
                    //rptParams[2] = new ReportParameter("PrintLastPage", "1");
                    //rptParams[3] = new ReportParameter("FinancialYear", reportFinYear);
                    //FileData = await Generate(new ReportViewer(), rptParams, BillingTemplate.ReportFileName, false, "BillingAccountStatement", "", "", false, false);
                    ReportExecutionService.ParameterValue[] reportParam = new ReportExecutionService.ParameterValue[4];

                    reportParam[0] = new ReportExecutionService.ParameterValue();
                    reportParam[0].Name = "AccountId";
                    reportParam[0].Value = AccountID;
                    reportParam[1] = new ReportExecutionService.ParameterValue();
                    reportParam[1].Name = "PeriodId";
                    reportParam[1].Value = PeriodID;
                    reportParam[2] = new ReportExecutionService.ParameterValue();
                    reportParam[2].Name = "PrintLastPage";
                    reportParam[2].Value = "1";
                    reportParam[3] = new ReportExecutionService.ParameterValue();
                    reportParam[3].Name = "FinancialYear";
                    reportParam[3].Value = reportFinYear;

                    await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");
                }

                //await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");

                //run the report
                const string deviceInfo = @"<DeviceInfo><Toolbar>False</Toolbar></DeviceInfo>";
                var response = await rsExec.RenderAsync(new RenderRequest(null, null, "PDF", deviceInfo));

                //spit out the result
                byteResults = response.Result;
            }
            catch (Exception Ex)
            {
                _logger.LogError($"Method [GenerateStatement] -- Controller [Accounts] --- Error : {Ex.Message}");

                string pathToTheFile = $"{_hostingEnvironment.WebRootPath}\\StatementFile\\Test.pdf";
                byteResults = System.IO.File.ReadAllBytes(pathToTheFile);
            }

            return byteResults;
        }

        #endregion GenerateStatement

        #endregion AvailableStatements

        #region PayAccount
        /// <summary>This method is used for the initial load of the PayAccount page </summary>
        /// <returns>A fully loaded page with required elements</returns>
        [HttpGet]
        public async Task<Task> PayAccount()
        {
            var user = await _userManager.GetUserAsync(User);

            return Task.CompletedTask;
        }
        #endregion PayAccount

        #region ViewStatementFile
        /// <summary></summary>
        /// <returns>/returns>
        [HttpGet]
        public async Task<IActionResult> ViewStatementFile(string AccountID, string BillPeriod, string MunicipalityName = "")
        {
            MemoryStream pdfStream = new MemoryStream();

            try
            {
                if (!string.IsNullOrEmpty(MunicipalityName)) HttpContext.Session.SetString("UserMunicipality", MunicipalityName);
                byte[] file = await GenerateStatement(AccountID, BillPeriod);

                pdfStream.Write(file, 0, file.Length);
                pdfStream.Position = 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [ViewStatementFile] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return new FileStreamResult(pdfStream, "application/pdf");
        }
        #endregion ViewStatementFile

        #region DownloadStatement
        /// <summary></summary>
        /// <returns>/returns>
        public async Task<IActionResult> DownloadStatement(string AccountID, string BillPeriod, string MunicipalityName = "")
        {
            byte[] file = null;
            string mimeType = null;

            try
            {
                if (!string.IsNullOrEmpty(MunicipalityName)) HttpContext.Session.SetString("UserMunicipality", MunicipalityName);
                file = await GenerateStatement(AccountID, BillPeriod);
                mimeType = "application/pdf";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [DownloadStatement] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return File(file, mimeType, "BillingAccountStatement.pdf");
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
        public async Task<IActionResult> CaptureMeterReadings(CaptureMeterReadingsViewModel Model, List<IFormFile> file)
        {
            var Validate = await ValidateMeterReading(Model);

            var user = await _userManager.GetUserAsync(User);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {
                try
                {
                    int ID = await LogMeterReadings(Model, user.UserName);

                    if (ID > 0)
                    {
                        var Files = await SaveFiles(file, ID);
                    }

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

        /// <summary>This method is used to save the files uploaded by the user.</summary>
        /// <param name="File">IFormFile instance used to collect the files uploaded by the user .</param>
        ///<param name="requestID">The ID of the entry of the complaint/Query inserted into the DB</param>
        /// <returns>An Error objected:
        /// --If object is empty,it means the files have been uploaded successfully.
        /// --If object is not empty,it means the files have been uploaded unsuccessfully.
        /// </returns>
        public async Task<Error> SaveFiles(List<IFormFile> File, int ReadingID)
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

                        MeterReadingFile FileObj = new MeterReadingFile
                        {
                            FileData = Data,
                            FileName = FileName,
                            FileMimeType = CommonMethods.GetMimeType(Path.GetExtension(FileName)),
                            ReadingID = ReadingID
                        };

                        var CreateDbEntry = await SaveMeterReadingFiles(FileObj);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";
                ErrorObj.ErrorDescription = "An error occurred,File(s) have not been uploaded successuflly.Please contact the system administrator.";

                _logger.LogError($"Method [SaveFiles] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ErrorObj);
        }

        #region API Calls

        /// <summary>This method is used to make a call to the back end API to create a meter reading entry into the database.</summary>
        /// <param name="Model">The CaptureMeterReadingsViewModel containing the relevant data to be created</param>
        /// <param name="Username">This parameter is the username of the logged in user.</param>
        /// <returns>
        /// The boolean value representing the outcome of the process:
        /// >TRUE = Successful
        /// >FALSE = Unsuccessful
        /// </returns>
        public async Task<int> LogMeterReadings(CaptureMeterReadingsViewModel Model, string Username)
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

                        var result = await client.PostAsync("Statement/LogMeterReadingByUser", content);

                        if (result.IsSuccessStatusCode)
                        {
                            RequestID = JsonConvert.DeserializeObject<RequestedId>(result.Content.ReadAsStringAsync().Result).ID;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";

                            _logger.LogInformation($"Method [LogMeterReadings] -- Controller [Accounts] --- Information : {result.IsSuccessStatusCode}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [LogMeterReadings] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(RequestID);
        }

        /// <summary>This method is used to make a call to the back end API to create a meter reading entry into the database for the uploaded Files.</summary>
        /// <param name="Model">The MeterReadingFile containing the relevant data to be created</param>
        /// <returns>
        /// The boolean value representing the outcome of the process:
        /// >TRUE = Successful
        /// >FALSE = Unsuccessful
        /// </returns>
        public async Task<bool> SaveMeterReadingFiles(MeterReadingFile Model)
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

                        var result = await client.PostAsync("Statement/SaveMeterReadingFile", content);

                        if (result.IsSuccessStatusCode)
                        {
                            status = true;
                        }
                        else
                        {
                            ViewBag.Error = "An error occurred, please contact the system administrator.";

                            _logger.LogInformation($"Method [SaveMeterReadingFiles] -- Controller [Accounts] --- Information : {result.IsSuccessStatusCode}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [SaveMeterReadingFiles] -- Controller [Accounts] --- Error : {ex.Message}");
            }

            return await Task.FromResult(status);
        }

        #endregion API Calls

        #endregion MeterReadings

        private async Task<string> GetUserMunicipality()
        {
            string strUserMunicipality;
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserMunicipality")))
            {
                var user = await _userManager.GetUserAsync(User);
                strUserMunicipality = user.MunicipalityName;
                HttpContext.Session.SetString("UserMunicipality", strUserMunicipality);
            }
            else
            {
                strUserMunicipality = HttpContext.Session.GetString("UserMunicipality");
            }

            return strUserMunicipality;
        }

        private string Get(string key)
        {
            return Request.Cookies[key];
        }

        private void Set(string key, string value, int? expireTime)
        {
            CookieOptions option = new CookieOptions();
            if (expireTime.HasValue)
                option.Expires = DateTime.Now.AddMinutes(expireTime.Value);
            else
                option.Expires = DateTime.Now.AddMilliseconds(10);
            Response.Cookies.Append(key, value, option);
        }

        private void Remove(string key)
        {
            Response.Cookies.Delete(key);
        }
    }
}