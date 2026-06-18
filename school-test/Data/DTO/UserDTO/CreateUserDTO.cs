using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO.UserDTO
{
    public class CreateUserDTO
    {
        [Required]
        public required string Name { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        public required string RoleName { get; set; }
    }
}
