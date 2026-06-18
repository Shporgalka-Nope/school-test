using System.ComponentModel.DataAnnotations;

namespace school_test.Data.DTO
{
    public class NewUserDTO
    {
        [Required]
        [StringLength(255 ,MinimumLength = 3)]
        public string Username { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Email { get; set; }
        
        [Required]
        [StringLength(50, MinimumLength = 8)]
        public string Password { get; set; }
    }
}
