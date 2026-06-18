using Microsoft.AspNetCore.Identity;
using school_test.Data.ReturnValues;
using school_test.Models;

namespace school_test.Services.Email
{
    /// <summary>
    /// Service responsible for email actions handling
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends email verification letter to given address and token
        /// </summary>
        /// <param name="receiverEmail">email address of reviever</param>
        /// <param name="token">email verification token</param>
        /// <returns></returns>
        public Task SendEmailVerification(string receiverEmail, string token);

        /// <summary>
        /// Check whether the email and corresponding user are valid for verification
        /// </summary>
        /// <param name="userEmail">user email string</param>
        /// <returns>Returns task containing user or failure information</returns>
        public Task<ValidationResult<ApplicationUser>> ValidateUser(string userEmail);
    }
}
