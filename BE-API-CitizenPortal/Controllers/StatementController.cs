using BE_API_CitizenPortal.Models.Statement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static BE_API_CitizenPortal.Models.Common.Common;

namespace BE_API_CitizenPortal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class StatementController : ControllerBase
    {
        #region Declarations
        private readonly ILogger<StatementController> _logger;
        private IConfiguration _configuration;

        #endregion Declarations

        #region Constructor
        public StatementController(ILogger<StatementController> logger, IConfiguration iConfig)
        {
            _logger = logger;
            _configuration = iConfig;
        }
        #endregion Constructor

        #region Api Methods

        #region GetStatementDetails
        /// <summary>This method is used to execute the Billing_EnquirySearchDataList_sp stored procedure and return the users available accounts.</summary>
        /// <param name="AccountNumber">The Account Number of the user used as a parameter to execute the stored procedure.</param>
        /// <param name="IDPassportNumber">The ID Passport number of the user used as a parameter to execute the stored procedure.</param>
        /// <returns>A completed result set of the AvailableStatements model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetStatementDetails")]
        public async Task<List<AvailableStatements>> GetStatementDetails([FromHeader, Required] string AccountNumber, [FromHeader, Required] string IDPassportNumber, [FromHeader, Required] string UserMunicipality)
        {
            AccountNumber = AccountNumber ?? throw new NullReferenceException("The Account field is required");
            IDPassportNumber = IDPassportNumber ?? throw new NullReferenceException("The ID/Passport Number field is required");

            List<AvailableStatements> lstStatements = new List<AvailableStatements>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Billing_EnquirySearchDataList_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("AccountID", AccountNumber);
                    cmd.Parameters.AddWithValue("OldAccount", "");
                    cmd.Parameters.AddWithValue("DeliveryAddress", "");
                    cmd.Parameters.AddWithValue("LocationAddress", "");
                    cmd.Parameters.AddWithValue("AllotmentArea", "");
                    cmd.Parameters.AddWithValue("EftNumber", "");
                    cmd.Parameters.AddWithValue("CompanyName", "");
                    cmd.Parameters.AddWithValue("IDRegistrationNumber", IDPassportNumber);
                    cmd.Parameters.AddWithValue("PassportNumber", "");
                    cmd.Parameters.AddWithValue("Trading", "");
                    cmd.Parameters.AddWithValue("AccountGroup", "");
                    cmd.Parameters.AddWithValue("SubAccountGroup", "");
                    cmd.Parameters.AddWithValue("EmailAddress", "");
                    cmd.Parameters.AddWithValue("MobileNumber", "");
                    cmd.Parameters.AddWithValue("HomeNumber", "");
                    cmd.Parameters.AddWithValue("WorkNumber", "");
                    cmd.Parameters.AddWithValue("FaxNumber", "");
                    cmd.Parameters.AddWithValue("PhysicalMeterNumber", "");
                    cmd.Parameters.AddWithValue("MeterLocatationAddress", "");
                    cmd.Parameters.AddWithValue("Rout", "");

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            AvailableStatements Statement = new AvailableStatements
                            {
                                AccountID = Reader["AccountID"].ToString(),
                                AccountNumber = Reader["AccountNumber"].ToString(),
                                PropertyID = Reader["PropertyID"].ToString(),
                                Name = Reader["NAME"].ToString(),
                                Address = Reader["ADDRESS"].ToString(),
                                LocationAddress = Reader["LocationAddress"].ToString(),
                                SGNumber = Reader["SGNumber"].ToString(),
                                AccountStatus = Reader["AccountStatus"].ToString(),
                                OutstandingAmount = double.Parse(Reader["OutStandingAmount"].ToString()),
                                OldAccountCode = Reader["OldAccountCode"].ToString(),
                                AddName = Reader["addNAME"].ToString(),
                                ContactDetails = Reader["ContactDetails"].ToString(),
                                AccountType = Reader["AccountType"].ToString()
                            };

                            lstStatements.Add(Statement);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetStatementDetails] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(lstStatements);
        }
        #endregion GetAvailableAccounts

        #region GetLinkedAccounts
        /// <summary>This method is used to retrieve the Accounts linked to a user.</summary>
        /// <param name="UserID">The userID of the logged in user of the Citizen Portal.</param>
        /// <param name="AccountNumber">The Account Number of the user used as a parameter to execute the stored procedure.</param>
        /// <returns>A completed result set of the LinkedAccounts model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetLinkedAccounts")]
        public async Task<List<LinkedAccounts>> GetLinkedAccounts([FromHeader, Required] string UserID, [FromHeader, Required] string AccountNumber)
        {
            UserID = UserID ?? throw new NullReferenceException("The UserID parameter is required");
            AccountNumber = AccountNumber ?? throw new NullReferenceException("The AccountNumber parameter is required");

            List<LinkedAccounts> lstLinkedAccounts = new List<LinkedAccounts>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Accounts_GetLinkedAccounts_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("AccountNumber", AccountNumber);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            LinkedAccounts accounts = new LinkedAccounts();
                            accounts.ID = Reader["ID"].ToString();
                            accounts.UserID = Reader["UserID"].ToString();
                            accounts.Username = Reader["Username"].ToString();
                            accounts.AccountID = Reader["AccountID"].ToString();
                            accounts.AccountNumber = Reader["AccountNumber"].ToString();
                            accounts.PropertyID = Reader["PropertyID"].ToString();
                            accounts.Name = Reader["Name"].ToString();
                            accounts.OldAccountCode = Reader["OldAccountCode"].ToString();

                            lstLinkedAccounts.Add(accounts);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetLinkedAccounts] -- Controller [Statement] --- Error : {ex.Message}");

                throw new Exception("Error occurred, please contact the system administrator.");
            }

            return await Task.FromResult(lstLinkedAccounts);
        }
        #endregion GetLinkedAccounts

        #region GetAvailableLinkedAccounts
        /// <summary>This method is used to retrieve the Available Accounts linked to a user.</summary>
        /// <param name="UserID">The userID of the logged in user of the Citizen Portal.</param>
        /// <returns>A completed result set of the LinkedAccounts model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetAvailableLinkedAccounts")]
        public async Task<List<LinkedAccounts>> GetAvailableLinkedAccounts([FromHeader, Required] string UserID)
        {
            UserID = UserID ?? throw new NullReferenceException("The UserID parameter is required");

            List<LinkedAccounts> lstLinkedAccounts = new List<LinkedAccounts>();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Accounts_GetAvailableLinkedAccounts_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("UserID", UserID);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            LinkedAccounts accounts = new LinkedAccounts();
                            accounts.ID = Reader["ID"].ToString();
                            accounts.UserID = Reader["UserID"].ToString();
                            accounts.Username = Reader["Username"].ToString();
                            accounts.AccountID = Reader["AccountID"].ToString();
                            accounts.AccountNumber = Reader["AccountNumber"].ToString();
                            accounts.PropertyID = Reader["PropertyID"].ToString();
                            accounts.Name = Reader["Name"].ToString();
                            accounts.OldAccountCode = Reader["OldAccountCode"].ToString();

                            lstLinkedAccounts.Add(accounts);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAvailableLinkedAccounts] -- Controller [Statement] --- Error : {ex.Message}");

                throw ex;
            }

            return await Task.FromResult(lstLinkedAccounts);
        }
        #endregion GetAvailableLinkedAccounts

        #region GetAvailableStatements
        /// <summary>This method is used to retrieve the Available Accounts information linked to an account.</summary>
        /// <param name="AccountID">This parameter is the Account Number needed to be queried</param>
        /// <returns>A completed result set of the AvailableAccountStatements model based on the parameter provided.</returns>
        [HttpGet]
        [Route("GetAvailableStatements")]
        public async Task<List<AvailableAccountStatements>> GetAvailableStatements([FromHeader, Required] string AccountID, [FromHeader, Required] string UserMunicipality)
        {
            AccountID = AccountID ?? throw new NullReferenceException("The AccountID parameter is required");

            List<AvailableAccountStatements> lstAvailableStatements = new List<AvailableAccountStatements>();
            var appSettings = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var portalUrl = appSettings.GetValue<string>("PortalUrl");
            var portalVirtualDirectory = appSettings.GetValue<string>("PortalVirtualDirectory");
            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" DECLARE @Root VARCHAR(50),@PrintPath VARCHAR(50),@EmailPath VARCHAR(50)" +
                                     @" SET @Root=(SELECT TOP 1 KeyValue FROM AAAA_ConfigSettings WHERE KeyName ='DocRootFolderPath')" +
                                     @" SET @PrintPath=(SELECT TOP 1 KeyValue FROM AAAA_ConfigSettings WHERE KeyName ='GeneratAccountStatementPrint')" +
                                     @" SET @EmailPath=(SELECT TOP 1 KeyValue FROM AAAA_ConfigSettings WHERE KeyName ='GeneratAccountStatementEmail')" +
                                     @" " +
                                     @" SELECT  DISTINCT TOP 1    BAS.Accountstatement_id," +
                                     @"                           BAS.BillperiodID," +
                                     @"                           BAS.FinancialYear," +
                                     @" 						  CONVERT(VARCHAR,CP.ConsolidatedStatementDate,101) AS StatementDate," +
                                     @" 						  CONVERT(VARCHAR,CP.DueDate,101) AS DueDate," +
                                     @"                           CASE WHEN RequestType='P' THEN  @Root+'\'+Replace(BAS.Financialyear,'/',' ')+@PrintPath+convert(VARCHAR(4),BAS.BillPeriodID)+'\'+FileLocatation+'.pdf'" +
                                     @"                           WHEN RequestType='E' THEN @Root+'\'+Replace(BAS.Financialyear,'/',' ')+@EmailPath+convert(VARCHAR(4),BAS.BillPeriodID)+'\'+FileLocatation+'.pdf'" +
                                     @"                           ELSE '' END  AS 'FilePath'," +
                                     @"                           CASE WHEN RequestType='P' THEN  +Replace(BAS.Financialyear,'/',' ')+Replace(@PrintPath,'\','/')+CONVERT(VARCHAR(4),BAS.BillPeriodID)+'/'+FileLocatation+'.pdf'" +
                                     @"                           WHEN RequestType='E' THEN +Replace(BAS.Financialyear,'/',' ')+Replace(@EmailPath,'\','/')+CONVERT(VARCHAR(4),BAS.BillPeriodID)+'/'+FileLocatation+'.pdf'" +
                                     @"                           ELSE '' END  AS 'FileUrl'," +
                                     @" 				          CP.ProcessingMonth 'Month'" +
                                     @" FROM Billing_AccountStatement BAS" +
                                     @" INNER JOIN Billing_CyclePeriod CP ON CP.BillPeriodID=BAS.BillPeriodID" +
                                     @" WHERE BAS.AccountID= " + AccountID +
                                     @" ORDER BY billperiodID DESC";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            AvailableAccountStatements Statements = new AvailableAccountStatements();
                            Statements.AccountStatementID = int.Parse(Reader["Accountstatement_id"].ToString());
                            Statements.BillingPeriodID = int.Parse(Reader["BillperiodID"].ToString());
                            Statements.FinancialYear = Reader["FinancialYear"].ToString();
                            Statements.StatementDate = Reader["StatementDate"].ToString();
                            Statements.DueDate = Reader["DueDate"].ToString();
                            Statements.FilePath = Reader["FilePath"].ToString();
                            Statements.FileUrl = portalUrl + portalVirtualDirectory + Reader["FileUrl"].ToString();
                            Statements.Month = Reader["Month"].ToString();

                            lstAvailableStatements.Add(Statements);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAvailableStatements] -- Controller [Statement] --- Error : {ex.Message}");

                throw ex;
            }

            return await Task.FromResult(lstAvailableStatements);
        }
        #endregion GetAvailableLinkedAccounts

        #region CreateAccountLink
        /// <summary>This method is used to create accounts links to a user.</summary>
        /// <param name="UserID">The userID of the logged in user of the Citizen Portal.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("CreateAccountLink")]
        public async Task<IActionResult> CreateAccountLink([FromHeader, Required] string UserID, [FromHeader, Required] string Username, [FromHeader, Required] string AccountID, [FromHeader, Required] string AccountNumber, [FromHeader, Required] string PropertyID, [FromHeader, Required] string Name, [FromHeader, Required] string OldAccountCode)
        {
            UserID = UserID ?? throw new NullReferenceException("The UserID parameter is required");
            AccountNumber = AccountNumber ?? throw new NullReferenceException("The AccountNumber parameter is required");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Accounts_CreateAccountLink_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("Username", Username);
                    cmd.Parameters.AddWithValue("AccountID", AccountID);
                    cmd.Parameters.AddWithValue("AccountNumber", AccountNumber);
                    cmd.Parameters.AddWithValue("PropertyID", PropertyID);
                    cmd.Parameters.AddWithValue("Name", Name);
                    cmd.Parameters.AddWithValue("OldAccountCode", OldAccountCode);

                    connection.Open();

                    int SqlStatement = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [CreateAccountLink] -- Controller [Statement] --- Error : {ex.Message}");

                throw ex;
            }

            Success success = new Success
            {
                Stauts = "Success"
            };

            return StatusCode(StatusCodes.Status200OK, success);
        }
        #endregion CreateAccountLink

        #region GetDetailedTransactionListData
        /// <summary>This method is used to execute the Billing_GetDetailedTransactionList_sp stored procedure and return the users account transaction data.</summary>
        /// <param name="AccountNumber">The Account Number of the user used as a parameter to execute the stored procedure.</param>
        /// <param name="FinYear">The Active Financial Year of the client.</param>
        /// <returns>A completed result set of the AvailableStatements model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetDetailedTransactionListData")]
        public async Task<IActionResult> GetDetailedTransactionListData([FromHeader, Required] string AccountNumber, [FromHeader, Required] string FinYear, [FromHeader, Required] string UserMunicipality)
        {

            List<DetailedTransactions> LstAccountInquiryData = new List<DetailedTransactions>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Billing_GetDetailedTransactionList_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("AccountId", AccountNumber);
                    cmd.Parameters.AddWithValue("FinYear", FinYear);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            DetailedTransactions AccountInquiryDataObj = new DetailedTransactions();
                            AccountInquiryDataObj.TransGroup = int.Parse(Reader["TransGroup"].ToString());
                            AccountInquiryDataObj.TransType = int.Parse(Reader["TransType"].ToString());
                            AccountInquiryDataObj.ServiceTypeId = int.Parse(Reader["ServiceTypeId"].ToString());
                            AccountInquiryDataObj.ServiceDescription = Reader["ServiceDesc"].ToString();
                            AccountInquiryDataObj.FinancialYear = Reader["FinancialYear"].ToString();
                            AccountInquiryDataObj.July = double.Parse(Reader["July"].ToString());
                            AccountInquiryDataObj.August = double.Parse(Reader["August"].ToString());
                            AccountInquiryDataObj.September = double.Parse(Reader["September"].ToString());
                            AccountInquiryDataObj.October = double.Parse(Reader["October"].ToString());
                            AccountInquiryDataObj.November = double.Parse(Reader["November"].ToString());
                            AccountInquiryDataObj.December = double.Parse(Reader["December"].ToString());
                            AccountInquiryDataObj.January = double.Parse(Reader["January"].ToString());
                            AccountInquiryDataObj.Febuary = double.Parse(Reader["February"].ToString());
                            AccountInquiryDataObj.March = double.Parse(Reader["March"].ToString());
                            AccountInquiryDataObj.April = double.Parse(Reader["April"].ToString());
                            AccountInquiryDataObj.May = double.Parse(Reader["May"].ToString());
                            AccountInquiryDataObj.June = double.Parse(Reader["June"].ToString());

                            LstAccountInquiryData.Add(AccountInquiryDataObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetDetailedTransactionListData] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(LstAccountInquiryData);
        }
        #endregion GetDetailedTransactionListData

        #region GetDetailedTransactionListDataMonthWise
        /// <summary>This method is used to execute the Billing_GetDetailedTransactionList_sp stored procedure and return the users account transaction data.</summary>
        /// <param name="AccountNumber">The Account Number of the user used as a parameter to execute the stored procedure.</param>
        /// <param name="FinYear">The Active Financial Year of the client.</param>
        /// <returns>A completed result set of the AvailableStatements model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetDetailedTransactionListDataMonthWise")]
        public async Task<IActionResult> GetDetailedTransactionListDataMonthWise([FromHeader, Required] string AccountNumber, [FromHeader, Required] string FinYear, [FromHeader] string MonthName, [FromHeader, Required] string UserMunicipality)
        {
            List<DetailedTransactionsMonthWise> lstDetailedTransactionsMonthWise = new List<DetailedTransactionsMonthWise>();
            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Billing_GetDetailedTransactionList_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("AccountId", AccountNumber);
                    cmd.Parameters.AddWithValue("FinYear", FinYear);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        List<DetailedTransactions> LstAccountInquiryData = new List<DetailedTransactions>();
                        while (Reader.Read())
                        {
                            DetailedTransactions AccountInquiryDataObj = new DetailedTransactions();
                            AccountInquiryDataObj.TransGroup = int.Parse(Reader["TransGroup"].ToString());
                            AccountInquiryDataObj.TransType = int.Parse(Reader["TransType"].ToString());
                            AccountInquiryDataObj.ServiceTypeId = int.Parse(Reader["ServiceTypeId"].ToString());
                            AccountInquiryDataObj.ServiceDescription = Reader["ServiceDesc"].ToString();
                            AccountInquiryDataObj.FinancialYear = Reader["FinancialYear"].ToString();
                            AccountInquiryDataObj.July = double.Parse(Reader["July"].ToString());
                            AccountInquiryDataObj.August = double.Parse(Reader["August"].ToString());
                            AccountInquiryDataObj.September = double.Parse(Reader["September"].ToString());
                            AccountInquiryDataObj.October = double.Parse(Reader["October"].ToString());
                            AccountInquiryDataObj.November = double.Parse(Reader["November"].ToString());
                            AccountInquiryDataObj.December = double.Parse(Reader["December"].ToString());
                            AccountInquiryDataObj.January = double.Parse(Reader["January"].ToString());
                            AccountInquiryDataObj.Febuary = double.Parse(Reader["February"].ToString());
                            AccountInquiryDataObj.March = double.Parse(Reader["March"].ToString());
                            AccountInquiryDataObj.April = double.Parse(Reader["April"].ToString());
                            AccountInquiryDataObj.May = double.Parse(Reader["May"].ToString());
                            AccountInquiryDataObj.June = double.Parse(Reader["June"].ToString());

                            LstAccountInquiryData.Add(AccountInquiryDataObj);
                        }

                        for (int i = 0; i < 12; i++)
                        {
                            DetailedTransactionsMonthWise DetailedTransactionsMonthWiseObj = new DetailedTransactionsMonthWise();
                            List<Service> lstService = new List<Service>();

                            if (i == 0) DetailedTransactionsMonthWiseObj.Month = "July";
                            else if (i == 1) DetailedTransactionsMonthWiseObj.Month = "August";
                            else if (i == 2) DetailedTransactionsMonthWiseObj.Month = "September";
                            else if (i == 3) DetailedTransactionsMonthWiseObj.Month = "October";
                            else if (i == 4) DetailedTransactionsMonthWiseObj.Month = "November";
                            else if (i == 5) DetailedTransactionsMonthWiseObj.Month = "December";
                            else if (i == 6) DetailedTransactionsMonthWiseObj.Month = "January";
                            else if (i == 7) DetailedTransactionsMonthWiseObj.Month = "February";
                            else if (i == 8) DetailedTransactionsMonthWiseObj.Month = "March";
                            else if (i == 9) DetailedTransactionsMonthWiseObj.Month = "April";
                            else if (i == 10) DetailedTransactionsMonthWiseObj.Month = "May";
                            else if (i == 11) DetailedTransactionsMonthWiseObj.Month = "June";

                            for (int j = 0; j < LstAccountInquiryData.Count; j++)
                            {
                                Service ServiceObj = new Service();
                                ServiceObj.Name = LstAccountInquiryData[j].ServiceDescription;
                                if (i == 0) ServiceObj.Amount = LstAccountInquiryData[j].July;
                                else if (i == 1) ServiceObj.Amount = LstAccountInquiryData[j].August;
                                else if (i == 2) ServiceObj.Amount = LstAccountInquiryData[j].September;
                                else if (i == 3) ServiceObj.Amount = LstAccountInquiryData[j].October;
                                else if (i == 4) ServiceObj.Amount = LstAccountInquiryData[j].November;
                                else if (i == 5) ServiceObj.Amount = LstAccountInquiryData[j].December;
                                else if (i == 6) ServiceObj.Amount = LstAccountInquiryData[j].January;
                                else if (i == 7) ServiceObj.Amount = LstAccountInquiryData[j].Febuary;
                                else if (i == 8) ServiceObj.Amount = LstAccountInquiryData[j].March;
                                else if (i == 9) ServiceObj.Amount = LstAccountInquiryData[j].April;
                                else if (i == 10) ServiceObj.Amount = LstAccountInquiryData[j].May;
                                else if (i == 11) ServiceObj.Amount = LstAccountInquiryData[j].June;

                                lstService.Add(ServiceObj);
                            }

                            DetailedTransactionsMonthWiseObj.Services = lstService;

                            lstDetailedTransactionsMonthWise.Add(DetailedTransactionsMonthWiseObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetDetailedTransactionListData] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            if (!string.IsNullOrEmpty(MonthName))
            {
                lstDetailedTransactionsMonthWise = lstDetailedTransactionsMonthWise.Where(x => x.Month.ToLower() == MonthName.ToLower()).ToList();
            }

            return Ok(lstDetailedTransactionsMonthWise);
        }
        #endregion GetDetailedTransactionListData

        #region LogMeterReadingByUser
        /// <summary>This API Method is used to insert a request made by an Account Holder.</summary>
        /// <param name="Model">The LogRequestViewModel class containing all data needed to be inserted.</param>
        /// <param name="Username">The Username of the logged in user.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("LogMeterReadingByUser")]
        public async Task<IActionResult> LogMeterReadingByUser([FromBody, Required] CaptureMeterReadingsViewModel Model, [FromHeader, Required] string Username)
        {
            Model = Model ?? throw new NullReferenceException("The CaptureMeterReadingsViewModel is empty.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            int RequestID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"     INSERT INTO  CP_Accounts_MeterReadings" +
                                     @"                   (" +
                                     @"                      [AccountNumber]," +
                                     @"                      [WaterReading]," +
                                     @"                      [ElectricityReading]," +
                                     @"                      [ReadingDate]," +
                                     @"                      [CapturedBy]," +
                                     @"                      [CapturedDate]" +
                                     @"                    )" +
                                     @"      OUTPUT Inserted.ReadingID " +
                                     @"      SELECT           @AccountNumber," +
                                     @"                       @WaterReading," +
                                     @"                       @ElectricityReading," +
                                     @"                       @ReadingDate," +
                                     @"                       @CapturedBy," +
                                     @"                       GETDATE()";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("AccountNumber", Model.AccountNumber);
                    cmd.Parameters.AddWithValue("WaterReading", Model.WaterReading);
                    cmd.Parameters.AddWithValue("ElectricityReading", Model.ElectricityReading);
                    cmd.Parameters.AddWithValue("ReadingDate", DateTime.Parse(Model.ReadingDate).ToString("MM/dd/yyyy HH:mm:ss"));
                    cmd.Parameters.AddWithValue("CapturedBy", Username);

                    connection.Open();

                    SqlDataReader Reader = await cmd.ExecuteReaderAsync();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            RequestID = int.Parse(Reader["ReadingID"].ToString());
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [LogMeterReadingByUser] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            RequestedId request = new RequestedId
            {
                ID = RequestID
            };

            return Ok(request);
        }
        #endregion LogMeterReadingByUser

        #region SaveMeterReadingFile
        /// <summary>This API Method is used to insert the files from the meter reading upload.</summary>
        /// <param name="Model">The MeterReadingFile class containing all data needed to be inserted.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("SaveMeterReadingFile")]
        public async Task<IActionResult> SaveMeterReadingFile([FromBody] MeterReadingFile Model)
        {
            Model = Model ?? throw new NullReferenceException("The Meter Reading File is empty.");
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"       INSERT INTO CP_Accounts_MeterReadingFiles " +
                                     @"  ( " +
                                     @"       [ReadingID] " +
                                     @"      ,[FileName] " +
                                     @"      ,[FileData] " +
                                     @"      ,[FileMimeType] " +
                                     @"      ,[UploadDate]   " +
                                     @"  ) " +
                                     @"  SELECT         @ReadingID " +
                                     @"                ,@FileName " +
                                     @"                ,@FileData " +
                                     @"                ,@FileMimeType " +
                                     @"                ,GETDATE()";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    string ReadingID = Model.ReadingID.ToString();
                    string FileName = Model.FileName;
                    byte[] fileBytes = Model.FileData;
                    string FileMimeType = Model.FileMimeType;

                    cmd.Parameters.AddWithValue("ReadingID", ReadingID);
                    cmd.Parameters.AddWithValue("FileData", fileBytes);
                    cmd.Parameters.AddWithValue("FileMimeType", FileMimeType);
                    cmd.Parameters.AddWithValue("FileName", FileName);

                    connection.Open();

                    int process = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [SaveMeterReadingFile] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            Success success = new Success
            {
                Stauts = "Success"
            };

            return StatusCode(StatusCodes.Status200OK, success);
        }
        #endregion SaveMeterReadingFile

        #region SaveMeterReadingFileForMobile
        /// <summary>This API Method is used to insert the files from the meter reading upload.</summary>
        /// <param name="ReadingID">The RequestID of the entry in the database</param>
        /// <param name="FileMimeType">The type of the file</param>
        /// <param name="file">The path of the file where it resides</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("SaveMeterReadingFileForMobile")]
        public async Task<IActionResult> SaveMeterReadingFileForMobile([FromForm] string ReadingID, [FromForm] UploadPhotoRequest file)
        {
            ReadingID = ReadingID ?? throw new NullReferenceException("The Reading ID field is required");
            file = file ?? throw new NullReferenceException("The Meter Reading File is required");
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"       INSERT INTO CP_Accounts_MeterReadingFiles " +
                                     @"  ( " +
                                     @"       [ReadingID] " +
                                     @"      ,[FileName] " +
                                     @"      ,[FileData] " +
                                     @"      ,[FileMimeType] " +
                                     @"      ,[UploadDate]   " +
                                     @"  ) " +
                                     @"  SELECT         @ReadingID " +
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

                    cmd.Parameters.AddWithValue("ReadingID", ReadingID);
                    cmd.Parameters.AddWithValue("FileData", fileBytes);
                    cmd.Parameters.AddWithValue("FileMimeType", FileMimeType);
                    cmd.Parameters.AddWithValue("FileName", FileName);

                    connection.Open();

                    int process = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [SaveMeterReadingFile] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            Success success = new Success
            {
                Stauts = "Success"
            };

            return StatusCode(StatusCodes.Status200OK, success);
        }
        #endregion SaveMeterReadingFile

        #region SavePaymentDetails
        /// <summary>This method is used insert the transaction about to be process into the CP_AccountPayment table.</summary>
        /// <param name="Model">The Accountpayment Model filled from the frontend.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("SavePaymentDetails")]
        public async Task<string> SavePaymentDetails([FromBody, Required] AccountPayment Model)
        {
            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            string ID = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Accounts_InsertPayments_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("ReferenceNumber", Model.ReferenceNumber);
                    cmd.Parameters.AddWithValue("AccountNumber", Model.AccountNumber);
                    cmd.Parameters.AddWithValue("VATNumber", Model.VATNumber);
                    cmd.Parameters.AddWithValue("Municipality", Model.Municipality);
                    cmd.Parameters.AddWithValue("Emailaddress", Model.Emailaddress);
                    cmd.Parameters.AddWithValue("TenderedAmount", Model.TenderedAmount);

                    var returnParameter = cmd.Parameters.Add("@ID", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            ID = Reader["ID"].ToString();
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [SavePaymentDetails] -- Controller [Statement] --- Error : {ex.Message}");

                throw ex;
            }

            return await Task.FromResult(ID);
        }
        #endregion SavePaymentDetails

        #region SavePayGatePaymentDetails
        /// <summary>This method is used insert the transaction about to be process into the CP_PayGateAccountPayments table.</summary>
        /// <param name="Model">The PayGateTransactions_AccountPayments Model filled from the frontend.</param>
        /// <returns>An OkResult instance(Status 200)</returns>
        [HttpPost]
        [Route("SavePayGatePaymentDetails")]
        public async Task<IActionResult> SavePayGatePaymentDetails([FromBody, Required] PayGateTransactions_AccountPayments Model)
        {
            Model = Model ?? throw new NullReferenceException("The PayGateTransactions_AccountPayments is empty.");

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            bool status = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Accounts_InsertPayGatePayments_sp", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    string email = Model.TransactionEmailAddress == null ? DBNull.Value.ToString() : " ";

                    cmd.Parameters.AddWithValue("AccountPaymentId", Model.AccountPaymentId);
                    cmd.Parameters.AddWithValue("PayGateTransactionId", Model.PayGateTransactionId);
                    cmd.Parameters.AddWithValue("PayGateRequestId", Model.PayGateRequestId);
                    cmd.Parameters.AddWithValue("TransactionStatus", Model.TransactionStatus);
                    cmd.Parameters.AddWithValue("Checksum", Model.Checksum);
                    cmd.Parameters.AddWithValue("Reference", Model.Reference);
                    cmd.Parameters.AddWithValue("AcquirerCode", Model.AcquirerCode);
                    cmd.Parameters.AddWithValue("StatusName", Model.StatusName);
                    cmd.Parameters.AddWithValue("AuthCode", Model.AuthCode);
                    cmd.Parameters.AddWithValue("TransactionStatusCode", Model.TransactionStatusCode);
                    cmd.Parameters.AddWithValue("TransactionStatusDescription", Model.TransactionStatusDescription);
                    cmd.Parameters.AddWithValue("ResultCode", Model.ResultCode);
                    cmd.Parameters.AddWithValue("ResultDescription", Model.ResultDescription);
                    cmd.Parameters.AddWithValue("Currency", Model.Currency);
                    string amount = Model.Amount.ToString();
                    amount = amount.Substring(0, amount.Length - 2);
                    cmd.Parameters.AddWithValue("Amount", amount);
                    cmd.Parameters.AddWithValue("RiskIndicator", Model.RiskIndicator);
                    cmd.Parameters.AddWithValue("Method", Model.Method);
                    cmd.Parameters.AddWithValue("Detail", Model.Detail);
                    cmd.Parameters.AddWithValue("DateTime", Model.DateTime);
                    cmd.Parameters.AddWithValue("TransactionType", Model.TransactionType);
                    cmd.Parameters.AddWithValue("TransactionEmailAddress", email);

                    connection.Open();

                    int SqlStatement = await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [SavePayGatePaymentDetails] -- Controller [Statement] --- Error : {ex.Message}");

                return StatusCode(StatusCodes.Status500InternalServerError, "Error occurred while processing your request, please contact the system administrator.");
            }

            return Ok(status);
        }
        #endregion SavePayGatePaymentDetails

        #region GetPaymentDetails
        /// <summary>This method is used to the payment being transacted.</summary>
        /// <param name="TransactionID">The ID stored int the CP_AccountPayment table.</param>
        /// <returns>A completed result set of the AccountPayment model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetPaymentDetails")]
        public async Task<AccountPayment> GetPaymentDetails([FromHeader, Required] string TransactionID)
        {
            TransactionID = TransactionID ?? throw new NullReferenceException("The TransactionID parameter is required");

            AccountPayment AccountPaymentOb = new AccountPayment();

            string connectionString = _configuration.GetConnectionString("CitizenPortalDatabase");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("CP_GetAccountPaymentByReferenceNumber", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("TransactionID", TransactionID);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            AccountPaymentOb.ReferenceNumber = Reader["ReferenceNumber"].ToString();
                            AccountPaymentOb.AccountNumber = Reader["AccountNumber"].ToString();
                            AccountPaymentOb.VATNumber = Reader["VATNumber"].ToString();
                            AccountPaymentOb.Municipality = Reader["Municipality"].ToString();
                            AccountPaymentOb.Emailaddress = Reader["Emailaddress"].ToString();
                            AccountPaymentOb.TenderedAmount = double.Parse(Reader["TenderedAmount"].ToString());
                            AccountPaymentOb.Date = DateTime.Parse(Reader["Date"].ToString());
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetPaymentDetails] -- Controller [Statement] --- Error : {ex.Message}");

                throw new Exception("Error occurred, please contact the system administrator.");
            }

            return await Task.FromResult(AccountPaymentOb);
        }
        #endregion GetPaymentDetails

        #region GetBillingPeriod
        /// <summary>This method is used to get all the billing periods for a Financial Year.</summary>
        /// <param name="FinYear">The financial Year for the Client.</param>
        /// <returns>A completed result set of the BillingPeriods model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetBillingPeriod")]
        public async Task<List<BillingPeriods>> GetBillingPeriod([FromHeader, Required] string FinYear, [FromHeader, Required] string UserMunicipality)
        {
            FinYear = FinYear ?? throw new NullReferenceException("The Fin Year field is required");

            List<BillingPeriods> lstBillingPeriods = new List<BillingPeriods>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"   SELECT     [Period_ID] " +
                                     @"             ,[PeriodInFinancialYear] " +
                                     @"             ,[FinancialYear] " +
                                     @"             ,[ProcessingMonth] " +
                                     @"   FROM Billing_Period " +
                                     @"   WHERE FinancialYear = '" + FinYear + "'";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            BillingPeriods BillingPeriodsObj = new BillingPeriods();
                            BillingPeriodsObj.PeriodID = int.Parse(Reader["Period_ID"].ToString());
                            BillingPeriodsObj.PeriodInFinancialYear = int.Parse(Reader["PeriodInFinancialYear"].ToString());
                            BillingPeriodsObj.FinancialYear = Reader["FinancialYear"].ToString();
                            BillingPeriodsObj.ProcessingMonth = Reader["ProcessingMonth"].ToString();

                            lstBillingPeriods.Add(BillingPeriodsObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetBillingPeriod] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(lstBillingPeriods);
        }
        #endregion GetBillingPeriod

        #region GetBillingOutstandingBalances
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBillingOutstandingBalances")]
        public async Task<IActionResult> GetBillingOutstandingBalances([FromHeader, Required] string AccountID, [FromHeader, Required] string UserMunicipality)
        {
            AccountID = AccountID ?? throw new NullReferenceException("The Account ID is required");

            OutstandingBalance OutstandingBalancesObj = new OutstandingBalance();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"   IF OBJECT_ID('tempdb..#tmpAccBalances') IS NOT NULL DROP TABLE #tmpAccBalances " +
                                     @"   " +
                                     @"  CREATE TABLE #tmpAccBalances (		 " +
                                     @"		TransType int NOT NULL, " +
                                     @"		ServiceTypeId int NOT NULL, " +
                                     @"		ServiceDesc nvarchar(200) NOT NULL, " +
                                     @"		TotalOutstanding decimal(18, 2) NOT NULL, " +
                                     @"		NewCharge decimal(18, 2) NOT NULL, " +
                                     @"		[Current] decimal(18, 2) NOT NULL, " +
                                     @"		Days30 decimal(18, 2) NOT NULL, " +
                                     @"		Days60 decimal(18, 2) NOT NULL, " +
                                     @"		Days90 decimal(18, 2) NOT NULL, " +
                                     @"		Days120 decimal(18, 2) NOT NULL, " +
                                     @"		Days150 decimal(18, 2) NOT NULL, " +
                                     @"		Days180Plus decimal(18, 2) NOT NULL, " +
                                     @"		Id nvarchar(200) NOT NULL, " +
                                     @"		Deposit decimal(18, 2) NOT NULL, " +
                                     @"		CuurentAccount varchar(100) NOT NULL " +
                                     @"		PRIMARY KEY CLUSTERED (TransType, ServiceTypeId) " +
                                     @"	) " +
                                     @" " +
                                     @"  INSERT INTO #tmpAccBalances " +
                                     $"  EXEC Billing_TotalBalanceDebtInquiry {AccountID},0 " +
                                     @"   " +
                                     @"  SELECT ISNULL(SUM(ISNULL(TotalOutstanding,0)),0) AS TotalOutstanding FROM #tmpAccBalances ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            OutstandingBalancesObj.TotalOutstanding = Decimal.Parse(Reader["TotalOutstanding"].ToString());
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetBillingOutstandingBalances] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return Ok(OutstandingBalancesObj);
        }
        #endregion GetBillingOutstandingBalances

        #region GetMunicipalityDetails
        /// <summary>This method is used to get all the billing periods for a Financial Year.</summary>
        /// <returns>A completed result set of the BillingPeriods model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetMunicipalityDetails")]
        public async Task<MunicipalityDetails> GetMunicipalityDetails([FromHeader, Required] string UserMunicipality)
        {
            MunicipalityDetails MunicipalityDetailsObj = new MunicipalityDetails();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @"  SELECT TOP (1) [Municipality_ID] " +
                                     @"                ,[MunicipalityNo] " +
                                     @"                ,[MunicipalityName] " +
                                     @"FROM Payroll_Municipality";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            MunicipalityDetailsObj.MunicipalityID = int.Parse(Reader["Municipality_ID"].ToString());
                            MunicipalityDetailsObj.MunicipalityNo = Reader["MunicipalityNo"].ToString();
                            MunicipalityDetailsObj.MunicipalityName = Reader["MunicipalityName"].ToString();
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetMunicipalityDetails] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(MunicipalityDetailsObj);
        }
        #endregion GetMunicipalityDetails

        #region GetAccountStatementsGeneralSettings
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAccountStatementsGeneralSettings")]
        public async Task<AccountStatementsGeneralSettings> GetAccountStatementsGeneralSettings([FromHeader, Required] string MunicipalityID, [FromHeader, Required] string UserMunicipality)
        {
            MunicipalityID = MunicipalityID ?? throw new NullReferenceException("The Municipality ID is required");

            AccountStatementsGeneralSettings GeneralSettingsObj = new AccountStatementsGeneralSettings();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                string Result = null;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT KeyValue " +
                                     @" FROM Billing_AccountStatementSettings  " +
                                     $" WHERE KeyName = 'General' AND MunicipalityId = {MunicipalityID}";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Result = Reader["KeyValue"].ToString();
                        }
                    }

                    if (Result != null)
                    {
                        GeneralSettingsObj = JsonConvert.DeserializeObject<AccountStatementsGeneralSettings>(Result);
                    }
                    else
                    {
                        GeneralSettingsObj.AccountStatement = 1;
                        GeneralSettingsObj.BulkGenerationStatement = 1;
                        GeneralSettingsObj.DetailedAccountStatement = 1;
                        GeneralSettingsObj.FileLocation = string.Empty;
                        GeneralSettingsObj.FileNamePreFix = string.Empty;
                        GeneralSettingsObj.IsPrintMailerPage = false;
                        GeneralSettingsObj.MaximumDetailTransactionCount = 0;
                        GeneralSettingsObj.NumberOfStatementsPerFile = 0;
                        GeneralSettingsObj.NumberOfStatementsPagePerFile = 1;
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAccountStatementsGeneralSettings] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(GeneralSettingsObj);
        }
        #endregion GetAccountStatementsGeneralSettings

        #region GetBillingTemplateSys
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBillingTemplateSys")]
        public async Task<List<Const_BillingTemplate_sys>> GetBillingTemplateSys([FromHeader, Required] string UserMunicipality)
        {
            List<Const_BillingTemplate_sys> LstBillingTemplate = new List<Const_BillingTemplate_sys>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT           BillingTemplate_ID, " +
                                     @"                  BillingTemplate,  " +
                                     @"                  Enabled,  " +
                                     @"                  DateCaptured, " +
                                     @"                  CapturerID, " +
                                     @"                  DateModified, " +
                                     @"                  ModifierID, " +
                                     @"                  UsedBy, " +
                                     @"                  ReportFileName " +
                                     @" FROM Const_BillingTemplate_sys " +
                                     @" WHERE [Enabled] = 1";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Const_BillingTemplate_sys BillingtempObj = new Const_BillingTemplate_sys();

                            BillingtempObj.BillingTemplate_ID = int.Parse(Reader["BillingTemplate_ID"].ToString());
                            BillingtempObj.BillingTemplate = Reader["BillingTemplate"].ToString();
                            BillingtempObj.Enabled = bool.Parse(Reader["Enabled"].ToString());
                            BillingtempObj.UsedBy = Reader["UsedBy"].ToString();
                            BillingtempObj.ReportFileName = Reader["ReportFileName"].ToString();

                            LstBillingTemplate.Add(BillingtempObj);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetBillingTemplateSys] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(LstBillingTemplate);
        }
        #endregion GetBillingTemplateSys

        #region GetFinYearByBillPeriod
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetFinYearByBillPeriod")]
        public async Task<string> GetFinYearByBillPeriod([FromHeader, Required] string BillPeriodID, [FromHeader, Required] string UserMunicipality)
        {
            BillPeriodID = BillPeriodID ?? throw new NullReferenceException("The bill period ID is required");

            string Result = null;

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT     FinancialYear " +
                                     @" FROM Billing_Period " +
                                     $" WHERE Period_ID = {BillPeriodID} ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Result = Reader["FinancialYear"].ToString();
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetFinYearByBillPeriod] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(Result);
        }
        #endregion GetFinYearByBillPeriod

        #region GetSetting
        /// <summary></summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSetting")]
        public async Task<string> GetSetting([FromHeader, Required] string KeyName, [FromHeader, Required] string UserMunicipality)
        {
            KeyName = KeyName ?? throw new NullReferenceException("The KeyName is required");

            string Result = null;

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" SELECT  TOP(1)   KeyValue " +
                                     @" FROM AAAA_ConfigSettings " +
                                     $" WHERE KeyName = '{KeyName}' ";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            Result = Reader["KeyValue"].ToString();
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetSetting] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(Result);
        }
        #endregion GetSetting

        #region GetAccTransDetailReport
        /// <summary>This method is used to execute the Billing_AccTransDetailReportMonthWise stored procedure and return the users available accounts.</summary>
        /// <param name="AccountNumber">The Account Number of the user used as a parameter to execute the stored procedure.</param>
        /// <param name="FinancialYear">The Financial Year of the user used as a parameter to execute the stored procedure.</param>
        /// <returns>A completed result set of the AccTransDetailReport model based on the parameters provided.</returns>
        [HttpGet]
        [Route("GetAccTransDetailReport")]
        public async Task<List<AccTransDetailReport>> GetAccTransDetailReport([FromHeader, Required] string AccountNumber, [FromHeader, Required] string FinancialYear, [FromHeader, Required] string UserMunicipality)
        {
            AccountNumber = AccountNumber ?? throw new NullReferenceException("The Account field is required");
            FinancialYear = FinancialYear ?? throw new NullReferenceException("The Financial Year field is required");

            List<AccTransDetailReport> lstAccTransDetail = new List<AccTransDetailReport>();

            string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Billing_AccTransDetailReportMonthWise", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("AccountID", AccountNumber);
                    cmd.Parameters.AddWithValue("FinancialYear", FinancialYear);
                    
                    connection.Open();

                    SqlDataReader Reader = cmd.ExecuteReader();

                    if (Reader.HasRows)
                    {
                        while (Reader.Read())
                        {
                            AccTransDetailReport accTransDetail = new AccTransDetailReport
                            {
                                AccountID = Reader["AccountID"].ToString(),
                                ProcessingMonth = Reader["ProcessingMonth"].ToString(),
                                OpenBalance = Reader["OpenBalance"].ToString(),
                                CloseBalance = Reader["CloseBalance"].ToString()
                            };

                            lstAccTransDetail.Add(accTransDetail);
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetAccTransDetailReport] -- Controller [Statement] --- Error : {ex.Message}");
                throw ex;
            }

            return await Task.FromResult(lstAccTransDetail);
        }
        #endregion GetAccTransDetailReport

        #endregion Api Methods

    }

    public class UploadPhotoRequest
    {
        public IFormFile File { get; set; }
        public string Name { get; set; }

        public string FileName { get; set; }
    }
}
