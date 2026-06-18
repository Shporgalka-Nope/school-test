using Microsoft.AspNetCore.Identity;
using school_test.Data.DTO.AuthenticationDTO;
using school_test.Data.ReturnValues;
using school_test.Models;

namespace school_test.Services.Authorization
{
    /// <summary>
    /// Authentication service interface
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Validates given user data
        /// </summary>
        /// <param name="email">Login email</param>
        /// <param name="password">Login password</param>
        /// <returns>Returns found user if credentials passed all the checks</returns>
        public Task<ValidationResult<ApplicationUser>> ValidateLoginDataAsync(string email, string password);

        /// <summary>
        /// Generates Access and Refresh Tokens, sets Refresh-Token in Secure HttpOnly Cookies
        /// </summary>
        /// <param name="user">User object</param>
        /// <param name="isPersistent">If true, will set older exp data for Refresh-token</param>
        /// <param name="httpResponse">HttpResponse object to write cookies in</param>
        /// <returns>User information object</returns>
        public Task<string> GenerateTokensAsync(ApplicationUser user, HttpResponse httpResponse);
    }
}
