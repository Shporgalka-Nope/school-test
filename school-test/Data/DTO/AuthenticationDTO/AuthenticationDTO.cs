using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.AuthenticationDTO
{
    /// <summary>
    /// User authentication data
    /// </summary>
    public class AuthenticationDTO
    {
        /// <summary>
        /// User email
        /// </summary>
        /// <example>example@mail.com</example>
        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        /// <summary>
        /// User password
        /// </summary>
        /// /// <example>very$hard#password1_3</example>
        [Required]
        public required string Password { get; set; }

        /// <summary>
        /// boolean value to keep user signed in for longer period
        /// </summary>
        public bool IsPersistent { get; set; } = false;
    }
}
