using Microsoft.AspNetCore.Identity;
using school_test.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace school_test.Data.DTO.UserDTO
{
    public class ReturnUserDTO
    {
        [Required]
        public required string UserId { get; set; }

        [Required]
        public required string UserName { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string RoleName { get; set; }

        [SetsRequiredMembers]
        public ReturnUserDTO(ApplicationUser user, string username, string rolename)
        {
            UserId = user.Id.ToString();
            Email = user.Email;
            UserName = username;
            RoleName = rolename;
        }

    }
}
