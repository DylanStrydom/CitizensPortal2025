using CitizenPortal.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace CitizenPortal.Controllers
{
    public class Profile : Controller
    {
        #region Declarations
        private readonly ILogger<Profile> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        #endregion Declarations

        #region Constructor
        public Profile(ILogger<Profile> logger, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        #endregion Constructor

        #region Profile Management

        #region Personal Information
        /// <summary>This method is used to for the initial load of the personal information page.</summary>
        /// <returns>The a fully loaded view page of the users personal information page.</returns>
        [HttpGet]
        public async Task<IActionResult> PersonalInformation()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User not found");
            }
            ViewBag.Flow = "Update";

            return View(user);
        }

        /// <summary>This method is used to for the post back functionality to update a user.</summary>
        /// <param name="User">The ApplicationUser model containing information to update</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> PersonalInformation(ApplicationUser Model)
        {
            try
            {
                var User = await _userManager.FindByIdAsync(Model.Id);

                User.DeliveryPostalCode = Model.DeliveryPostalCode;
                User.DeliverySuburb = Model.DeliverySuburb;
                User.DeliveryTown = Model.DeliveryTown;
                User.HomeNumber = Model.HomeNumber;
                User.WorkNumber = Model.WorkNumber;
                User.NonStandAddLine1 = Model.NonStandAddLine1;
                User.NonStandAddLine2 = Model.NonStandAddLine2;
                User.NonStandAddLine3 = Model.NonStandAddLine3;
                User.PO_ADDNonStandAddLine1 = Model.PO_ADDNonStandAddLine1;
                User.PO_ADDNonStandAddLine2 = Model.PO_ADDNonStandAddLine2;
                User.PO_ADDNonStandAddLine3 = Model.PO_ADDNonStandAddLine3;
                User.PO_ADDDeliveryPostalCode = Model.PO_ADDDeliveryPostalCode;
                User.PO_ADDDeliverySuburb = Model.PO_ADDDeliverySuburb;
                User.PO_ADDDeliveryTown = Model.PO_ADDDeliveryTown;
                User.MobileNumber = Model.MobileNumber;
                User.Email = Model.Email;


                var Result = await _userManager.UpdateAsync(User);

                if (!Result.Succeeded)
                {
                    ViewBag.Error = "Unsuccessful";
                }


            }
            catch (Exception ex)
            {
                ViewBag.Error = "Unsuccessful";
                _logger.LogError($"Controller:[Profile]  --  Method:[PersonalInformation(POST)] ----- Error : {ex.Message}");
            }

            ViewBag.Flow = "Result";

            return View();
        }
        #endregion Personal Information

        #endregion Profile Management

        #region SignOut
        public async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();

            string Url = "~/Identity/Account/Login";
            return LocalRedirect(Url);
        }
        #endregion SignOut

    }
}
