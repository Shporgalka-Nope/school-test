using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.DTO.AuthenticationDTO;
using school_test.Data.ReturnValues;
using school_test.Data.Tokens;
using school_test.Models;
using school_test.Services.Authorization;
using school_test.Services.Token;
using Scriban.Syntax;
using System.Security.Claims;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class AuthenticationController : ControllerBase
    {
        private IAuthService _authService;
        private UserManager<ApplicationUser> _userManager;
        private ITokenService _tokenService;

        public AuthenticationController(
            IAuthService authService, 
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService)
        {
            _authService = authService;
            _userManager = userManager;
            _tokenService = tokenService;
        }

        /// <summary>
        /// Validates login credentials (email and password). 
        /// On success, returns user data and an Access Token, while setting a Refresh Token in an HttpOnly cookie.
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /Authentication/LoginWithPassword
        ///     {
        ///         "Email": "exampleEmail@mail.com",
        ///         "Password": "examplePassword"
        ///     }
        ///     
        /// </remarks>
        /// <param name="authenticationDTO">User credentials object</param>
        /// <returns>User data and an Access Token</returns>
        /// <response code="200">Successful login; Refresh and Access tokens generated</response>
        /// <response code="400">Login failed due to invalid credentials or user lockout</response>

        [HttpPost("LoginWithPassword")]
        [ProducesResponseType(typeof(UserInfoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] AuthenticationDTO authenticationDTO)
        {
            ValidationResult<ApplicationUser> authValidationResult = await _authService.ValidateLoginDataAsync(
                authenticationDTO.Email, 
                authenticationDTO.Password);

            if (!authValidationResult.IsSuccess)
            {
                return Problem(
                    detail: authValidationResult.ErrorMessage, 
                    statusCode: authValidationResult.StatusCode, 
                    title: "Authentication failed");
            }
            
            string accessToken = await _authService.GenerateTokensAsync(
                authValidationResult.Value, 
                this.Response);

            string[] roleName = (await _userManager.GetRolesAsync(authValidationResult.Value)).ToArray();
            if (roleName.Length > 1) throw new Exception("User is not supposed to have muntiple roles");

            return Ok(new UserInfoDTO(authValidationResult.Value, accessToken, roleName[0]));    
        }

        [HttpGet("GetNewAccessToken")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromServices] ApplicationDBContext context)
        {
            string? userId = await GetUserIdFromCookie(context);
            if(userId != null)
            {
                ApplicationUser? user = await _userManager.FindByIdAsync(userId);
                if (user != null && (user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.UtcNow)) 
                {
                    Request.Cookies.TryGetValue("Refresh-Token", out string? refreshToken);
                    ValidationResult<bool> result = await _tokenService.ValidateRefreshTokenAsync(refreshToken!, user);
                    if(result.IsSuccess)
                    {
                        return Ok(await _authService.GenerateTokensAsync(user, Response));
                    }
                }
            }
            return Unauthorized();
        }

        private async Task<string?> GetUserIdFromCookie(ApplicationDBContext context)
        {
            if (Request.Cookies.TryGetValue("Refresh-Token", out string? refreshToken))
            {
                string? userId = (await context.UserTokens.FirstOrDefaultAsync(t => t.Value == refreshToken))?.UserId.ToString();
                return userId;
            }
            return null;
        }
    }
}
