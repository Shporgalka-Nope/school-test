using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using school_test.Data;
using school_test.Data.ReturnValues;
using school_test.Models;
using school_test.Services.Email;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmailController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        private IEmailService _emailService;
        public EmailController(UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        /// <summary>
        /// Generates and responds with email verification token
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     Get /Email/SendEmailVerificationLetter?userEmail=someEmail@mail.com
        /// 
        /// </remarks>
        /// <param name="userEmail">user email as a string</param>
        /// <returns>Email verification token</returns>
        /// <response code="404">User with this email doesnt exist</response>
        [HttpGet("SendEmailVerificationLetter")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get([FromQuery] string userEmail)
        {
            ValidationResult<ApplicationUser> result = await _emailService.ValidateUser(userEmail);
            if(!result.IsSuccess)
            {
                return Problem(
                    detail: result.ErrorMessage,
                    statusCode: result.StatusCode,
                    title: "Confirmation failed");
            }

            string emailConfirmToken = await _userManager.GenerateEmailConfirmationTokenAsync(result.Value);
            await _emailService.SendEmailVerification(userEmail, emailConfirmToken);
            return Ok();
        }
    }
}
