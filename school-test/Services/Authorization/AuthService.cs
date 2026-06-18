using Microsoft.AspNetCore.Identity;
using school_test.Data.Consts;
using school_test.Data.DTO.AuthenticationDTO;
using school_test.Data.ReturnValues;
using school_test.Data.Tokens;
using school_test.Models;
using school_test.Services.Token;

namespace school_test.Services.Authorization
{
    public class AuthService : IAuthService
    {
        private UserManager<ApplicationUser> _userManager;
        private ITokenService _tokenService;
        public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<string> GenerateTokensAsync(
            ApplicationUser user, 
            HttpResponse httpResponse)
        {
            // Create new Refresh-Token and put it into HttpsOnlyCookie
            RefreshToken refreshToken = await _tokenService.CreateNewRefreshToken(user);
            httpResponse.Cookies.Append("Refresh-Token", refreshToken.ToString(), new CookieOptions
            {
                Expires = refreshToken.Expires,
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
            });
                
            // Create and return the new Access-Token
            string token = await _tokenService.CreateNewJwtSecurityTokenAsync(user);
            return token;
        }
        
        public async Task<ValidationResult<ApplicationUser>> ValidateLoginDataAsync(
            string email, 
            string password)
        {
            // Check if user exists
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user == null) return ValidationResult<ApplicationUser>
                    .Failed(ResponseFailureConst.UserCredsAreInvalid, StatusCodes.Status401Unauthorized);

            // Check if user is locked out
            if (await _userManager.IsLockedOutAsync(user)) return ValidationResult<ApplicationUser>
                    .Failed(ResponseFailureConst.UserLockedOut, StatusCodes.Status401Unauthorized);

            // Check password
            if (!await _userManager.CheckPasswordAsync(user, password.Trim()))
            {
                await _userManager.AccessFailedAsync(user);
                return ValidationResult<ApplicationUser>
                    .Failed(ResponseFailureConst.UserCredsAreInvalid, StatusCodes.Status401Unauthorized);
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            if(!await _userManager.IsEmailConfirmedAsync(user))
            {
                return ValidationResult<ApplicationUser>
                    .Failed(ResponseFailureConst.EmailNotConfirmed, StatusCodes.Status401Unauthorized);
            }

            return ValidationResult<ApplicationUser>.Success(user);
        }
    }
}
