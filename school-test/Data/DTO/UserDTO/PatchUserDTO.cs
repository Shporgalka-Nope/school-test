using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.UserDTO
{
    public class PatchUserDTO
    {
        [Required]
        public required string UserId { get; set; }

        [Required]
        public required string Username { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        public required string RoleName { get; set; }
    }
}
