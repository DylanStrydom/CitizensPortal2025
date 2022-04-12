using CitizenPortal.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static CitizenPortal.Models.Common.Common;

namespace CitizenPortal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private IConfiguration _configuration;

        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger, UserManager<ApplicationUser> userManager, IConfiguration iConfig)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _configuration = iConfig;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            InputModel Input = new InputModel();
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            returnUrl ??= Url.Content("~/");

            var SiteDetailsobj = await GetSiteDetails();
            string MuniName = SiteDetailsobj.Where(x => x.KeyName == "MuniName").Select(x => x.KeyValue).FirstOrDefault();
            string ActiveFinYear = SiteDetailsobj.Where(x => x.KeyName == "ActiveFinYear").Select(x => x.KeyValue).FirstOrDefault();
            ActiveFinYear = String.IsNullOrEmpty(ActiveFinYear) ? " " : ActiveFinYear;
            ViewData["SiteName"] = MuniName;
            //HttpContext.Session.SetString("ActiveFinYear", "2020/2021");
            HttpContext.Session.SetString("ActiveFinYear", ActiveFinYear);

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            var SiteDetails = await GetSiteDetails();
            string MuniName = SiteDetails.Where(x => x.KeyName == "MuniName").Select(x => x.KeyValue).FirstOrDefault();

            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    return RedirectToAction("Dashboard", "Home");
                }
                if (result.RequiresTwoFactor)
                {
                    ViewData["SiteName"] = MuniName;

                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    ViewData["SiteName"] = MuniName;

                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ViewData["SiteName"] = MuniName;

                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }



            ViewData["SiteName"] = MuniName;

            // If we got this far, something failed, redisplay form
            return Page();
        }

        #region API Calls
        /// <summary></summary>
        /// <returns> </returns>
        public async Task<List<SiteDetails>> GetSiteDetails()
        {
            List<SiteDetails> siteDetailsObj = new List<SiteDetails>();

            try
            {
                string ApiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value;
                string ApiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value;

                var client = new RestClient($"{ApiUrl}/Common/GetSiteDetails");
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/x-www-form-urlencoded");
                request.AddHeader("ApiKey", ApiKey);

                IRestResponse response = client.Execute(request);

                var result = response.Content;

                if (response.IsSuccessful)
                {
                    siteDetailsObj = JsonConvert.DeserializeObject<List<SiteDetails>>(result);
                }
                else
                {
                    _logger.LogError($"Method [GetSiteName] -- Area [Login] --- Error : {response.ErrorException}");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"Method [GetSiteName] -- Area [Login] --- Error : {ex.Message}");
            }

            return await Task.FromResult(siteDetailsObj);
        }
        #endregion API Calls
    }
}
