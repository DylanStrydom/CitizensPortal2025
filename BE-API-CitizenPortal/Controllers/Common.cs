using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using static BE_API_CitizenPortal.Models.Common.Common;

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
        /// <summary></summary>
        /// <returns></returns>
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

                    SqlDataReader Reader = await  cmd.ExecuteReaderAsync();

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


        #endregion
    }
}
