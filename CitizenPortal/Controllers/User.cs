using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CitizenPortal.Controllers
{
    public class User : Controller
    {
        #region Declarations
        RoleManager<IdentityRole> _roleManager;
        #endregion Declarations

        #region Constructors
        public User(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        #endregion Constructors

        #region CreateRole
        public IActionResult CreateRole()
        {
            return View(new IdentityRole());
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(IdentityRole role)
        {
            await _roleManager.CreateAsync(role);
            return RedirectToAction("Index","Home");
        }
        #endregion
    }
}
