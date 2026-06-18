using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace school_test.Data.DTO.UserDTO
{
    public class GetAllUsersDTO
    {
        [Required]
        public required string UserId { get; set; }
    }
}
