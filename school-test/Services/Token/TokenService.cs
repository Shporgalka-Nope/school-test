using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using school_test.Data.Consts;
using school_test.Data.ReturnValues;
using school_test.Data.Tokens;
using school_test.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace school_test.Services.Token
{
    public class TokenService : ITokenService
    {
        private UserManager<ApplicationUser> _userManager;
        public TokenService(UserManager<ApplicationUser> userManager) 
        {
            _userManager = userManager;
        }

        public async Task<string> CreateNewJwtSecurityTokenAsync(ApplicationUser user)
        {
            Claim[] claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, (await _userManager.GetRolesAsync(user))[0]),
            };

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: JWTAuthOptions.ISSUER,
                audience: JWTAuthOptions.AUDIENCE,
                claims: claims,
                expires: DateTime.UtcNow.AddSeconds(5),
                signingCredentials: new SigningCredentials(
                    JWTAuthOptions.GetSymmetricSecurityKey(),
                    SecurityAlgorithms.HmacSha256));

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(token);
        }

        public async Task<RefreshToken> CreateNewRefreshToken(ApplicationUser user)
        {
            RefreshToken refreshToken = new(Guid.NewGuid().ToString());

            await _userManager.SetAuthenticationTokenAsync(
                user,
                JWTAuthOptions.ISSUER,
                "Refresh-Token",
                refreshToken.ToString());

            return refreshToken;
        }

        public async Task<ValidationResult<string>> ValidateEmailVerificationTokenAsync(
            string userEmail, 
            string encodedToken)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
            {
                return ValidationResult<string>.Failed(
                    ResponseFailureConst.UserNotFoundByEmail,
                    StatusCodes.Status404NotFound);
            }

            string token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));
            IdentityResult result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return ValidationResult<string>.Failed(
                    ResponseFailureConst.TokenInvalid,
                    StatusCodes.Status401Unauthorized);
            }

            return ValidationResult<string>.Success(string.Empty);
        }

        /// <summary>
        /// Checks if the given refresh-token is valid via checking its exp date and current user's refresh-token
        /// </summary>
        /// <param name="stringRefreshToken">Refresh-token to check</param>
        /// <param name="user">User who has the token</param>
        /// <returns>Returns validationresult object with bool value, true if passed all the checks otherwise false</returns>
        public async Task<ValidationResult<bool>> ValidateRefreshTokenAsync(string stringRefreshToken, ApplicationUser user)
        {
            bool parseResult = RefreshToken.TryParse(stringRefreshToken, null, out RefreshToken refreshToken);
            string? trueRefreshToken = await _userManager.GetAuthenticationTokenAsync(
                user, JWTAuthOptions.ISSUER, "Refresh-Token");
            
            if (!parseResult 
                || refreshToken!.Expires < DateTime.UtcNow 
                || trueRefreshToken == null
                || trueRefreshToken != stringRefreshToken)
            {
                ValidationResult<bool> result = ValidationResult<bool>
                    .Failed(string.Empty, StatusCodes.Status400BadRequest);
            }

            ValidationResult<bool> validationResult = ValidationResult<bool>
                    .Success(true);

            return validationResult;
        }
    }
}
