using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.DTO.UserDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.User
{
    public class UserService : IUserService
    {
        private ApplicationDBContext _context;
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<ApplicationRole> _roleManager;
        public UserService(ApplicationDBContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<ICollection<Discipline>> GetAvaiableDisciplinesAsync(string userId) => _context.Disciplines.ToList();
        
        public async Task<ICollection<Test>> GetOwnedTestsAsync(string userId)
        {

            ApplicationUser? user = await _context.Users
                .Include(u => u.OwnedTests)
                    .ThenInclude(t => t.Discipline)
                .Include(u => u.OwnedTests)
                    .ThenInclude(t => t.Questions)
                .FirstOrDefaultAsync();

            if (user == null) return new List<Test>();
            return user.OwnedTests.ToList();
        }
        public async Task<ReturnUserDTO?> CreateNewUser(CreateUserDTO createUser)
        {
            ApplicationUser newUser = new()
            {
                Email = createUser.Email,
                UserName = createUser.Email,
                Disciplines = _context.Disciplines.ToList(),
                EmailConfirmed = true
            };
            IdentityResult result = await _userManager.CreateAsync(newUser, createUser.Password.Trim());
            await _context.SaveChangesAsync();
            await _userManager.AddClaimAsync(newUser, new Claim("Fullname", createUser.Name));
            await _userManager.AddToRoleAsync(newUser, createUser.RoleName);
            await _context.SaveChangesAsync();
            ReturnUserDTO returnUser = new(newUser,
                (await _userManager.GetClaimsAsync(newUser)).FirstOrDefault(c => c.Type == "Fullname")!.Value,
                (await _userManager.GetRolesAsync(newUser)).FirstOrDefault()!);

            return result.Succeeded ? returnUser : null;
        }
        public async Task<ReturnUserDTO?> PatchUser(PatchUserDTO patch)
        {
            ApplicationUser? foundUser = await _userManager.FindByIdAsync(patch.UserId);
            if(foundUser == null) return null;

            foundUser.Email = patch.Email;
            foundUser.UserName = patch.Email;

            await _userManager.ReplaceClaimAsync(foundUser, (await _userManager
                .GetClaimsAsync(foundUser)).FirstOrDefault(c => c.Type == "Fullname")!, new Claim("Fullname", patch.Username));

            string token = await _userManager.GeneratePasswordResetTokenAsync(foundUser);
            await _userManager.ResetPasswordAsync(foundUser, token, patch.Password);

            var roles = (await _userManager.GetRolesAsync(foundUser)).ToArray();
            await _userManager.RemoveFromRolesAsync(foundUser, roles);
            await _userManager.AddToRoleAsync(foundUser, (await _roleManager.FindByNameAsync(patch.RoleName))!.Name!);

            ReturnUserDTO returnUser = new(foundUser,
                (await _userManager.GetClaimsAsync(foundUser)).FirstOrDefault(c => c.Type == "Fullname").Value,
                (await _userManager.GetRolesAsync(foundUser)).FirstOrDefault());

            return returnUser;
        }
        public async Task DeleteUser(string userId)
        {
            ApplicationUser? foundUser = await _userManager.FindByIdAsync(userId);
            await _userManager.DeleteAsync(foundUser!);
            return;
        }
        public async Task<List<ReturnUserDTO>> GetAllUsersAsync()
        {
            List<ApplicationUser> users = await _userManager.Users.ToListAsync();
            List<ReturnUserDTO> returnUsers = new();
            foreach (ApplicationUser user in users) 
            {
                ReturnUserDTO returnUser = new(user,
                (await _userManager.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == "Fullname")?.Value ?? user.Email!,
                (await _userManager.GetRolesAsync(user)).FirstOrDefault()!);
                returnUsers.Add(returnUser);
            }
            return returnUsers;
        }
        
    }
}
