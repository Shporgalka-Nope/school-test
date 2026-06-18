using Microsoft.AspNetCore.Identity;
using school_test.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace school_test.Data.DTO.AuthenticationDTO
{
    /// <summary>
    /// Basic information about the user.
    /// </summary>
    public class UserInfoDTO
    {
        /// <summary>
        /// The full name of the user.
        /// </summary>
        /// <example>Александра Юлия Дмитриевна</example>
        [Required]
        public string? Username { get; set; }

        /// <summary>
        /// The email address of the user.
        /// </summary>
        /// <example>examplemail@mail.com</example>
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// The access token for the user.
        /// </summary>
        [Required]
        public string Token { get; set; }

        /// <summary>
        /// The access level (role) of the user.
        /// </summary>
        /// <example>Admin</example>
        [Required]
        public string? Role {  get; set; }

        /// <summary>
        /// Initializes a new instance of the UserInfoDTO class.
        /// </summary>
        /// <param name="user">The Identity User containing core account data.</param>
        /// <param name="token">The access token for the user.</param>
        /// <param name="role">The string value with the user's role name.</param>
        public UserInfoDTO(ApplicationUser user, string token, string role)
        {
            
            Username = user.UserName;
            Email = user.Email!;
            Token = token;
            Role = role;
        }
    }
}
