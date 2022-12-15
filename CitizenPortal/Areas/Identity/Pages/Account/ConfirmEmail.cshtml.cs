using System.Text;
using System.Threading.Tasks;
using CitizenPortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CitizenPortal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public ConfirmEmailModel(UserManager<ApplicationUser> userManager, IConfiguration iConfig)
        {
            _userManager = userManager;
            _configuration = iConfig;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{userId}'.");
            }

            if (code == "Mobile-Registration")
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string SQLText = @" UPDATE AspNetUsers" +
                                     @" SET EmailConfirmed = @EmailConfirmed " +
                                     @" WHERE Id = @UserID";

                    SqlCommand cmd = new SqlCommand(SQLText, connection);

                    cmd.Parameters.AddWithValue("EmailConfirmed", 1);
                    cmd.Parameters.AddWithValue("UserID", userId);

                    connection.Open();

                    await cmd.ExecuteNonQueryAsync();

                    connection.Close();
                    connection.Dispose();
                }

                StatusMessage = "Thank you for confirming your email.";
            }
            else
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                var result = await _userManager.ConfirmEmailAsync(user, code);
                StatusMessage = result.Succeeded ? "Thank you for confirming your email." : "Error confirming your email.";
            }
            return Page();
        }
    }
}
