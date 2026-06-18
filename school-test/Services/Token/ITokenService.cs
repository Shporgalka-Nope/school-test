using Microsoft.AspNetCore.Identity;
using school_test.Data.ReturnValues;
using school_test.Data.Tokens;
using school_test.Models;
using System.IdentityModel.Tokens.Jwt;

namespace school_test.Services.Token
{
    /// <summary>
    /// Service to work with authentication tokens
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Creates a refresh-token out of random Guid value and writes it to the AspNetUserTokens
        /// </summary>
        /// <param name="user">User class</param>
        /// <returns>Refresh-Token as a string value</returns>
        public Task<RefreshToken> CreateNewRefreshToken(ApplicationUser user);

        /// <summary>
        /// Creates a new Access-Token using user claims
        /// </summary>
        /// <param name="user">User object</param>
        /// <returns>Returns a task object with string representation of JWT access-token</returns>
        public Task<string> CreateNewJwtSecurityTokenAsync(ApplicationUser user);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="encodedToken"></param>
        /// <returns></returns>
        public Task<ValidationResult<string>> ValidateEmailVerificationTokenAsync(string userEmail, string encodedToken);

        public Task<ValidationResult<bool>> ValidateRefreshTokenAsync(string stringRefreshToken, ApplicationUser user);
    }
}
