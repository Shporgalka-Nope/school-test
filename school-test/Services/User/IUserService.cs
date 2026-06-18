using school_test.Data.DTO.UserDTO;
using school_test.Models;

namespace school_test.Services.User
{
    public interface IUserService
    {
        public Task<ICollection<Discipline>> GetAvaiableDisciplinesAsync(string userId);

        public Task<ICollection<Test>> GetOwnedTestsAsync(string userId);
        public Task<ReturnUserDTO?> CreateNewUser(CreateUserDTO createUser);
        public Task<ReturnUserDTO?> PatchUser(PatchUserDTO patch);
        public Task DeleteUser(string userId);
        public Task<List<ReturnUserDTO>> GetAllUsersAsync();
    }
}
