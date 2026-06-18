using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using school_test.Models;
using System.Buffers.Text;
using System.Text;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VerifyTokensController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        public VerifyTokensController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("LoginWithToken")]
        public async Task<IActionResult> Get(
            [FromQuery] string userEmail, 
            [FromQuery] string encodedToken)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null) 
            {
                
            
            }
            string token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));
            IdentityResult result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return Ok();
            }
            return Problem(
                
                );
        }
    }
}
