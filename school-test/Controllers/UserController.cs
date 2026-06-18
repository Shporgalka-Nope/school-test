using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using school_test.Data;
using school_test.Data.DTO;
using school_test.Data.DTO.AuthenticationDTO;
using school_test.Data.DTO.UserDTO;
using school_test.Data.Tokens;
using school_test.Models;
using school_test.Services.User;
using System.Security.Claims;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private IUserService _userService;
        private ApplicationDBContext _dbContext;
        private UserManager<ApplicationUser> _userManager;
        public UserController(IUserService userService, ApplicationDBContext dbContext, UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _dbContext = dbContext;
            _userManager = userManager;
        }

        [HttpGet("GetAvailableDisciplines")]
        [Authorize]
        [ProducesResponseType(typeof(DisciplinesDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableDisciplines()
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            List<Discipline> disciplines = new(await _userService.GetAvaiableDisciplinesAsync(userId));

            DisciplinesDTO disciplinesDTO = new DisciplinesDTO()
            {
                Disciplines = disciplines,
            };
            return Ok(disciplinesDTO);
        }

        [HttpGet("GetOwnedTests")]
        [Authorize]
        [ProducesResponseType(typeof(TestsDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOwnedTests()
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            List<Test> tests = new(await _userService.GetOwnedTestsAsync(userId));

            TestsDTO testsDTO = new TestsDTO()
            {
                Tests = tests,
            };
            return Ok(testsDTO);
        }

        [HttpPost("Create")]
        [Authorize]
        [ProducesResponseType(typeof(ReturnUserDTO) ,StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateUserDTO createUser)
        {
            ReturnUserDTO? newUser = await _userService.CreateNewUser(createUser);
            return newUser != null ? Created(string.Empty, newUser) : BadRequest();
        }

        [HttpGet("GetAll")]
        [Authorize]
        [ProducesResponseType(typeof(ReturnUserDTO[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            List<ReturnUserDTO> users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPatch("Patch")]
        [Authorize]
        [ProducesResponseType(typeof(ReturnUserDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> Patch([FromBody] PatchUserDTO patchUser)
        {
            ReturnUserDTO? newUser = await _userService.PatchUser(patchUser);
            return newUser != null ? Ok(newUser) : BadRequest();
        }

        [HttpDelete("Delete")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Patch([FromQuery] string userId)
        {
            await _userService.DeleteUser(userId);
            return NoContent();
        }

        [HttpGet("Logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete("Refresh-Token", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
            });

            return Ok();
        }

        [HttpGet("Statistics")]
        [Authorize]
        [ProducesResponseType(typeof(UserStatisticsDTO[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatistics()
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            ApplicationUser user = await _userManager.Users
                .Include(u => u.Attempts)
                .ThenInclude(a => a.Test)
                .ThenInclude(t => t.Discipline)
                .FirstOrDefaultAsync(u => u.Id == userId);

            List<UserStatisticsDTO> userStat = new();
            foreach (Attempt att in user.Attempts)
            {
                if(att.Score != null)
                {
                    UserStatisticsDTO newStat = new();
                        newStat.TestName = att.Test.Title;
                        newStat.UserName = (await _userManager.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == "Username")?.Value ?? user.Email;
                        newStat.Score = att.Score.Value;
                        newStat.Discipline = att.Test.Discipline?.Title ?? "";

                    userStat.Add(newStat);
                }
            }

            return Ok(userStat);
        }

        //[HttpPost("whoAmI")]
        //public async Task<IActionResult> Post()
        //{

        //}
    }
}
