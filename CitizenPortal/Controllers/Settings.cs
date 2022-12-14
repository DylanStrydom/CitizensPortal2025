using CitizenPortal.Data;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.QueriesAndComplaints;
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
    public class Settings : Controller
    {
        #region Declarations
        private readonly ILogger<Settings> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        #endregion Declarations

        #region Constructor
        public Settings(ILogger<Settings> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig, IWebHostEnvironment env)
        {
            _logger = logger;
            _userManager = userManager;
            _configuration = iConfig;
            _hostingEnvironment = env;
        }
        #endregion Constructor

        #region AddLatestNews
        [HttpGet]
        public async Task<IActionResult> AddLatestNews()
        {
            ViewBag.Flow = "AddLatestNews";

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddLatestNews(LatestNews Model, IFormFile file)
        {
            var Validate = await ValidateLatestNews(Model);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {
                try
                {
                    var user = await _userManager.GetUserAsync(User);

                    var files = HttpContext.Request.Form.Files;

                    Model.ImagePath = $"../NewsImages/[NewsID]/{file.FileName}";

                    int SaveNews = await AddNewsArticle(Model, user.UserName);

                    if (SaveNews != 0)
                    {
                        foreach (var fileItem in files)
                        {
                            if (fileItem.Length > 0)
                            {
                                var filePath = $"{_hostingEnvironment.WebRootPath}\\NewsImages\\{SaveNews}\\{fileItem.FileName}";

                                if (!Directory.Exists(Path.GetDirectoryName(filePath)))
                                {
                                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                                }

                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await fileItem.CopyToAsync(stream);
                                }
                            }
                        }
                    }
                    else
                    {
                        ViewBag.Error = "An error occurred, please contact the system administrator.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";

                    _logger.LogError($"Method [AddLatestNews(POST)] -- Controller [Common] --- Error : {ex.Message}");
                }

            }
            else
            {
                ViewBag.Error = Validate.ErrorDescription;
                ViewBag.Flow = "AddLatestNews";
            }

            ViewBag.Flow = "Result";

            return View(Model);
        }

        /// <summary>This method is used to Validate the Users input from the Add latest news page.</summary>
        /// <param name="Model">The LatestNews Model taken as a parameter to be validated.</param>
        /// <returns>The Error Object containing the errors picked up by the rules set out in the method.</returns>
        public async Task<Error> ValidateLatestNews(LatestNews Model)
        {
            Error ErrorOBJ = new Error();

            var files = HttpContext.Request.Form.Files;

            if (String.IsNullOrEmpty(Model.Description))
            {
                ErrorOBJ.ErrorDescription = "The Description field is required.";

                return await Task.FromResult(ErrorOBJ);
            }

            if (String.IsNullOrEmpty(Model.Message))
            {
                ErrorOBJ.ErrorDescription = "The Message field is required.";

                return await Task.FromResult(ErrorOBJ);
            }

            if (HttpContext.Request.Form.Files == null)
            {
                ErrorOBJ.ErrorDescription = "An image is needed to be uploaded.";

                return await Task.FromResult(ErrorOBJ);
            }

            return await Task.FromResult(ErrorOBJ);
        }

        #region API Calls
        /// <summary>This method is used to make a call to the back end API to create a meter reading entry into the database.</summary>
        /// <param name="Model">The CaptureMeterReadingsViewModel containing the relevant data to be created</param>
        /// <param name="Username">This parameter is the Username of the logged in user.</param>
        /// <returns>
        /// The boolean value representing the outcome of the process:
        /// >TRUE = Successful
        /// >FALSE = Unsuccessful
        /// </returns>
        public async Task<int> AddNewsArticle(LatestNews Model, string Username)
        {
            bool status = false;

            int NewsID = 0;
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

                        var result = await client.PostAsync("Common/CaptureLatestNews", content);

                        if (result.IsSuccessStatusCode)
                        {
                            NewsID = int.Parse(await result.Content.ReadAsStringAsync());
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

                _logger.LogError($"Method [AddNewsArticle] -- Controller [Common] --- Error : {ex.Message}");
            }

            return await Task.FromResult(NewsID);
        }
        #endregion API Calls

        #endregion AddLatestNews

        #region AddDepartment
        [Authorize(Roles = "Clark")]
        [HttpGet]
        public async Task<IActionResult> AddDepartment()
        {
            var User = await GetUsers();
            var UserDDL = (from tbl1 in User select new { Fullname = tbl1.FullName, IDValue = tbl1.UserID }).ToList();
            ViewBag.UserDDL = UserDDL;

            ViewBag.Flow = "AddDepartment";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(Departments Model)
        {
            var Validate = await ValidateDepartment(Model);

            if (String.IsNullOrEmpty(Validate.ErrorDescription))
            {

                try
                {
                    var Res = await AddDepartments(Model);

                    if (Res == 0)
                    {
                        ViewBag.Error = "An error occurred, please contact the system administrator.";
                    }

                    ViewBag.Flow = "Result";
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                    ViewBag.Flow = "Result";
                }
            }
            else
            {
                ViewBag.Error = Validate.ErrorDescription;
                ViewBag.Flow = "AddDepartment";

                var User = await GetUsers();
                var UserDDL = (from tbl1 in User select new { Fullname = tbl1.FullName, IDValue = tbl1.UserID }).ToList();
                ViewBag.UserDDL = UserDDL;

                return View(Model);
            }

            return View();
        }

        public async Task<Error> ValidateDepartment(Departments Model)
        {
            Error ErrorObj = new Error();

            try
            {

                if (String.IsNullOrEmpty(Model.DepartmentCode))
                {
                    ErrorObj.ErrorDescription = "Please enter a department code before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (String.IsNullOrEmpty(Model.DepartmentName))
                {
                    ErrorObj.ErrorDescription = "Please enter a department name before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (String.IsNullOrEmpty(Model.DepartmentDescription))
                {
                    ErrorObj.ErrorDescription = "Please enter a department description before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }

                if (String.IsNullOrEmpty(Model.DepartmentAdminUsername))
                {
                    ErrorObj.ErrorDescription = "Please select a department admin before clicking on the Submit button.";

                    return await Task.FromResult(ErrorObj);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [ValidateDepartment] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");
            }

            return await Task.FromResult(ErrorObj);
        }

        #region API Methods
        public async Task<List<Users>> GetUsers()
        {
            List<Users> UsersObj = new List<Users>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;


                var client = new RestClient($"{ApiUrl}/Common/GetUsers");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    UsersObj = JsonConvert.DeserializeObject<List<Users>>(result);
                }
                else
                {
                    ViewBag.Error = "An error occurred, please contact the system administrator.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred, please contact the system administrator.";

                _logger.LogError($"Method [GetUsers] -- Controller [QueriesAndComplaints] --- Error : {ex.Message}");

            }

            return await Task.FromResult(UsersObj);
        }

        public async Task<int> AddDepartments(Departments Model)
        {
            int Row = 0;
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

                        var result = await client.PostAsync("Common/AddDepartment", content);

                        if (result.IsSuccessStatusCode)
                        {
                            Row = int.Parse(await result.Content.ReadAsStringAsync());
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

                _logger.LogError($"Method [AddDepartments] -- Controller [Common] --- Error : {ex.Message}");
            }

            return await Task.FromResult(Row);
        }
        #endregion API Methods

        #endregion AddDepartment
    }
}
