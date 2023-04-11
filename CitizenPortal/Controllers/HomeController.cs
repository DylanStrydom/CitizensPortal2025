using CitizenPortal.Data;
using CitizenPortal.Models;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;
using LuhnNet;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Nancy.Json;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;

namespace CitizenPortal.Controllers
{
    public class HomeController : Controller
    {
        #region Declarations
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        #endregion Declarations

        #region Constructor
        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig, IWebHostEnvironment env)
        {
            _logger = logger;
            _userManager = userManager;
            _configuration = iConfig;
            _hostingEnvironment = env;
        }
        #endregion Constructor

        public async Task<IActionResult> Index()
        {

            return View();
        }

        #region Dashboard
        /// <summary>This method is used to load the Dashboard page</summary>
        /// <returns>A fully rendered page.</returns>
        public async Task<IActionResult> Dashboard()
        {
            DashboardViewModel Model = new DashboardViewModel();

            try
            {
                var user = await _userManager.GetUserAsync(User);

                var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                Model.LstAccountOutstandingAmounts = new List<AccountOutstandingAmounts>();

                foreach (var item in lstAvailableAccounts)
                {
                    AccountOutstandingAmounts Data = new AccountOutstandingAmounts();
                    Data.Balance = await GetOutstandingBalances(item.AccountNumber);
                    Data.AccountNumber = item.AccountNumber;


                    Model.LstAccountOutstandingAmounts.Add(Data);
                }
                Model.LstLatestNews = await GetNews_Latest();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [Dashboard] -- Controller [Home] --- Error : {ex.Message}");
            }

            return View(Model);
        }

        [HttpPost]
        public async Task<IActionResult> Dashboard(DashboardViewModel Model, IFormCollection colForm)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!String.IsNullOrEmpty(colForm["BtnPayment"]))
            {
                try
                {
                    PaymentViewModel VM = new PaymentViewModel();
                    Set("AccountNumberAS", Model.AccountPaymentViewModelsObj.Reference, 30);
                    string notifyUrl = _configuration.GetSection("Utilipay").GetSection("AccountNotifyUrl").Value,
                    retrunUrl = _configuration.GetSection("Utilipay").GetSection("AccountReturnUrl").Value;
                    _logger.LogError($"Set AccountNumberAS Home Controller: " + Model.AccountPaymentViewModelsObj.Reference);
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
                        Model.LstAccountOutstandingAmounts = new List<AccountOutstandingAmounts>();
                        foreach (var item in lstAvailableAccounts)
                        {
                            AccountOutstandingAmounts Data = new AccountOutstandingAmounts();
                            Data.Balance = await GetOutstandingBalances(item.AccountNumber);
                            Data.AccountNumber = item.AccountNumber;

                            Model.LstAccountOutstandingAmounts.Add(Data);
                        }
                        Model.LstLatestNews = await GetNews_Latest();
                    }
                    catch (Exception excep)
                    {
                        ViewBag.Error = "An error occurred, please contact the system administrator.";

                        _logger.LogError($"Method [Dashboard] -- Controller [Home] --- Error : {excep.Message}");
                    }
                }
            }
            else
            {
                try
                {
                    var lstAvailableAccounts = await GetAvailableAccounts(user.Id);
                    var AvailableAccountsddl = (from tbl1 in lstAvailableAccounts select new { Account = tbl1.AccountNumber, Description = tbl1.AccountNumber + " - " + tbl1.Name }).ToList();
                    ViewBag.AvailableAccountsddl = AvailableAccountsddl;

                    foreach (var item in lstAvailableAccounts)
                    {
                        AccountOutstandingAmounts Data = new AccountOutstandingAmounts();
                        Data.Balance = await GetOutstandingBalances(item.AccountNumber);
                        Data.AccountNumber = item.AccountNumber;

                        Model.LstAccountOutstandingAmounts.Add(Data);
                    }
                    Model.LstLatestNews = await GetNews_Latest();
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [Dashboard] -- Controller [Home] --- Error : {ex.Message}");
                }
            }

            return View(Model);
        }

        public async Task<IActionResult> PayAccountApp()
        {
            DashboardViewModel model = new DashboardViewModel();
            try
            {
                var reference = (!string.IsNullOrEmpty(Request.Query["Reference"])) ? Request.Query["Reference"].ToString() : string.Empty;
                var emailAddress = (!string.IsNullOrEmpty(Request.Query["EmailAddress"])) ? Request.Query["EmailAddress"].ToString() : string.Empty;
                var amount = (!string.IsNullOrEmpty(Request.Query["Amount"])) ? Request.Query["Amount"].ToString() : string.Empty;
                model.AccountPaymentViewModelsObj = new AccountPaymentViewModels();
                model.AccountPaymentViewModelsObj.Reference = reference;
                model.AccountPaymentViewModelsObj.EmailAddress = emailAddress;
                model.AccountPaymentViewModelsObj.Amount = Convert.ToDouble(amount);
                PaymentViewModel VM = new PaymentViewModel();
                Set("AccountNumberAS", reference, 30);
                string notifyUrl = _configuration.GetSection("Utilipay").GetSection("AccountNotifyUrl").Value,
                retrunUrl = _configuration.GetSection("Utilipay").GetSection("AccountReturnUrl").Value;

                VM.ValueCollection = WebPayment_Call(await PayGate_AccountPaymentInsertAsync(model), notifyUrl, retrunUrl);
                VM._Url = _configuration.GetSection("Utilipay").GetSection("PayGate_PayHostUrl").Value;

                return View("PayAccount", VM);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [Dashboard] -- Controller [Home] --- Error : {ex.Message}");
            }

            return View(model);
        }

        #region API Calls
        /// <summary>This method is used to make a call to the back-end API to retrieve the latest news</summary>
        /// <returns>A list of the LatestNews Model data and properties</returns>
        public async Task<List<LatestNews>> GetNews_Latest()
        {
            List<LatestNews> LstLatestNews = new List<LatestNews>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Common/GetAllLatestNews");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    LstLatestNews = JsonConvert.DeserializeObject<List<LatestNews>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [GetNews_Latest] -- Controller [Home] --- Error : {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetNews_Latest] -- Controller [Home] --- Error : {ex.Message}");
            }

            return await Task.FromResult(LstLatestNews);
        }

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

        /// <summary>This method is used to make a call to the back-end API to retrieve the latest outstanding balances.</summary>
        /// <returns></returns>
        public async Task<decimal> GetOutstandingBalances(string AcccountID)
        {
            decimal balance = 0;

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;
                string strUserMunicipality = await GetUserMunicipality();
                var client = new RestClient($"{ApiUrl}/Statement/GetBillingOutstandingBalances");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);
                request.AddHeader("AccountID", AcccountID);
                request.AddHeader("UserMunicipality", strUserMunicipality);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    balance = JsonConvert.DeserializeObject<OutstandingBalance>(result).TotalOutstanding;
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [GetOutstandingBalances] -- Controller [Home] --- Error : {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetOutstandingBalances] -- Controller [Home] --- Error : {ex.Message}");
            }

            return await Task.FromResult(balance);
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

            //NameValueCollection nvc = new NameValueCollection();
            //nvc.Add("PAYGATE_ID", "10011072130");
            //nvc.Add("PAY_REQUEST_ID", "B6D845E7-0AE3-493C-84A1-ED0ACCC84555");
            //nvc.Add("REFERENCE", "77");
            //nvc.Add("CHECKSUM", "29226361f9474edcc39a04701569f06e");

            //return nvc;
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
        public async Task<WebPayment_Parameters> PayGate_AccountPaymentInsertAsync(DashboardViewModel model)
        {
            try
            {
                DateTime PayGate_TransactionDate = DateTime.Now;

                //Insert to DB
                AccountPayment aPayment = new AccountPayment();
                aPayment.ReferenceNumber = model.AccountPaymentViewModelsObj.Reference;
                string strUserMunicipality = await GetUserMunicipality();
                aPayment.Municipality = strUserMunicipality;
                aPayment.AccountNumber = model.AccountPaymentViewModelsObj.Reference;
                aPayment.VATNumber = "";//model.VATNumber;
                aPayment.Emailaddress = model.AccountPaymentViewModelsObj.EmailAddress;
                aPayment.TenderedAmount = model.AccountPaymentViewModelsObj.Amount + model.AccountPaymentViewModelsObj.ConvenienceFee;
                aPayment.Date = PayGate_TransactionDate;

                int ID = await SavePaymentDetails(aPayment);
                //Invoke Payment
                WebPayment_Parameters scp = new WebPayment_Parameters()
                {
                    title = "",
                    firstname = aPayment.ReferenceNumber,
                    lastname = "",
                    emailAddress = aPayment.Emailaddress,
                    merchantOrderId = ID,
                    currency = "ZAR",
                    amount = aPayment.TenderedAmount.Value,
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
            var userName = "accountpayments@utilipay.co.za";
            var password = "Password1!";
            using (var client = new HttpClient())
            {
                //setup client
                client.BaseAddress = new Uri("http://utiliswitch-dev-api.azurewebsites.net/");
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
            try
            {
                var luhn = Luhn.CalculateCheckDigit(referenceNumber);
                if (String.IsNullOrEmpty(referenceNumber))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The reference number field is required." });
                }

                if (String.IsNullOrEmpty(Amount))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The Amount field is required." });
                }

                if (!CommonMethods.CheckIfNumeric(Amount))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { errorMessage = "The Amount field is requires a numerical value." });
                }

                var securityToken = await GetAPIToken();
                var distributorId = _configuration.GetSection("DistributorId").Value;
                var productTypeId = _configuration.GetSection("ProductTypeId").Value;
                var Data = new
                {
                    distributorId = distributorId,
                    productTypeId = productTypeId,
                    parameter1 = $"1002{referenceNumber.TrimStart(new Char[] { '0' })}{Luhn.CalculateCheckDigit(referenceNumber)}",
                    parameter2 = "",
                    Amount = Amount,
                };

                string jsonData = JsonConvert.SerializeObject(Data);

                var client = new RestClient("http://utiliswitch-dev-api.azurewebsites.net/api/product/lookup");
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
                _logger.LogError($"Method [AccountLookup] -- Controller [Home] --- Error : {Ex.Message}");

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(new { errorMessage = "An error occurred please contact system administrator." });
            }
        }
        #endregion AccountLookup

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
        #endregion Classes

        #endregion UtiliPayment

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

        #endregion Dashboard

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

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
