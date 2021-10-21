using CitizenPortal.Data;
using CitizenPortal.Models;
using CitizenPortal.Models.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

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
                Model.LstLatestNews = await GetNews_Latest();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [Dashboard] -- Controller [Home] --- Error : {ex.Message}");
            }

            return View(Model);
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
        #endregion API Calls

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

    }
}
