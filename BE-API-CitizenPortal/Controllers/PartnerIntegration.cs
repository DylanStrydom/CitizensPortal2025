using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using Newtonsoft.Json;
using BE_API_CitizenPortal.Models.MunicipalityDictionary;

namespace BE_API_CitizenPortal.Controllers
{
	[Route("[controller]")]
	[ApiController]
	[Produces("application/json")]
	public class PartnerIntegration : Controller
	{
		#region Declarations
		private readonly ILogger<Common> _logger;
		private readonly IConfiguration _configuration;

		#endregion Declarations

		#region Constructor
		public PartnerIntegration(ILogger<Common> logger, IConfiguration iConfig)
		{
			_logger = logger;
			_configuration = iConfig;
		}
		#endregion Constructor

		#region API Calls

		#region VerifyAccount
		/// <summary>This Method is used to verify account.</summary>
		/// <returns>An OkResult instance(Status 200) with active / in-active.</returns>
		[HttpGet]
		[Route("VerifyAccount")]
		public async Task<string> VerifyAccount([FromHeader, Required] int accountNumber, [FromHeader, Required] string municipality, [FromHeader] string iDNumber, [FromHeader] string passportNumber)
		{
			string UserMunicipality = MunicipalityDictionary.GetMunicipalityValue(municipality);
			string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);
			string Result = null;
			try
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					string SQLText = @" SELECT Sta.StatusDesc FROM Cons_Account ACC " +
									 @" INNER JOIN CONST_Status Sta On ACC.AccountStatusId = Sta.Status_ID " +
									 $" WHERE account_ID = '{accountNumber}' ";

					SqlCommand cmd = new SqlCommand(SQLText, connection);

					connection.Open();

					SqlDataReader Reader = cmd.ExecuteReader();

					if (Reader.HasRows)
					{
						while (Reader.Read())
						{
							Result = Reader["StatusDesc"].ToString();
						}
					}

					connection.Close();
					connection.Dispose();
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"Method [VerifyAccount] -- Controller [PartnerIntegration] --- Error : {ex.Message}");
				throw ex;
			}

			return await Task.FromResult(Result);
		}
		#endregion VerifyAccount

		#region GetOutstandingAccountBalance
		/// <summary>This Method is used to retrieve get outstanding account balance.</summary>
		/// <returns>An OkResult instance(Status 200) with the outstanding account balance.</returns>
		[HttpGet]
		[Route("GetOutstandingAccountBalance")]
		public async Task<string> GetOutstandingAccountBalance([FromHeader, Required] int accountNumber, [FromHeader, Required] string municipality, [FromHeader] string iDNumber, [FromHeader] string passportNumber)
		{
			string UserMunicipality = MunicipalityDictionary.GetMunicipalityValue(municipality);
			string connectionString = _configuration.GetConnectionString("EMSDatabase").Replace("#DynamicName#", UserMunicipality);
			string Result = null;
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
									 $"  EXEC Billing_TotalBalanceDebtInquiry {accountNumber},0 " +
									 @"   " +
									 @"  SELECT ISNULL(SUM(ISNULL(TotalOutstanding,0)),0) AS TotalOutstanding FROM #tmpAccBalances ";

					SqlCommand cmd = new SqlCommand(SQLText, connection);

					connection.Open();

					SqlDataReader Reader = cmd.ExecuteReader();

					if (Reader.HasRows)
					{
						while (Reader.Read())
						{
							Result = Reader["TotalOutstanding"].ToString();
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

			return await Task.FromResult(Result);
		}
		#endregion GetOutstandingAccountBalance

		#endregion API Calls
	}
}
