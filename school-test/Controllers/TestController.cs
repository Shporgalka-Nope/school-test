using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.DTO;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using school_test.Services.AttemptService;
using school_test.Services.Tests;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class TestController : ControllerBase
    {
        private ITestService _testService;
        private IAttemptService _attemptService;
        private ApplicationDBContext _dbContext;
        private UserManager<ApplicationUser> _userManager;

        public TestController(ITestService testService, 
            IAttemptService attemptService, 
            ApplicationDBContext dbContext, 
            UserManager<ApplicationUser> userManager)
        {
            _testService = testService;
            _attemptService = attemptService;
            _dbContext = dbContext;
            _userManager = userManager;
        }

        [HttpPost("Create")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(Test), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTest([FromBody] CreateTestDTO createTestDTO)
        {
            ValidationResult<Test> result = await _testService.CreateAsync(User, createTestDTO);
            return result.IsSuccess ? Ok(result.Value) : BadRequest();
        }

        [HttpGet("Get")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(Test), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTestById([FromQuery] string testId)
        {
            ValidationResult<Test> result = await _testService.GetTestByIdAsync(testId);
            return result.IsSuccess ? Ok(result.Value) : BadRequest();
        }

        [HttpPatch("Patch")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(Test), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTest([FromBody] EditTestInfoDTO createTestDTO) 
        {
            ValidationResult<Test> result = await _testService.EditAsync(User, createTestDTO);
            return result.IsSuccess ? Ok(result.Value) : BadRequest();
        }

        [HttpDelete("Delete")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteTest([FromBody] TestIdDTO testIdDTO)
        {
            ValidationResult<string> result = await _testService.DeleteAsync(User, testIdDTO.TestId);
            return result.IsSuccess ? NoContent() : BadRequest();
        }

        [HttpGet("Publish")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PublishTest([FromQuery] string testId)
        {
            ValidationResult<string> result = await _testService.PublishById(User, testId);
            return result.IsSuccess ? Ok() : Problem(statusCode: result.StatusCode);
        }

        [HttpGet("GetPublishedWidgetData")]
        [Authorize]
        [ProducesResponseType(typeof(ICollection<GetPublishedWidgetDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPublishedWidgetData()
        {
            ICollection<GetPublishedWidgetDTO> testsList = _testService.GetPublishedWidgetData();
            return Ok(testsList);
        }

        [HttpGet("StartTest")]
        [Authorize]
        [ProducesResponseType(typeof(GetPublicQuestions), StatusCodes.Status200OK)]
        public async Task<IActionResult> StartTest([FromQuery] string testId)
        {
            Test? foundTest = await _testService.FindPublishedTestAsync(testId);
            if(foundTest == null) return Problem(statusCode: StatusCodes.Status404NotFound);

            Attempt attempt = await _attemptService.CreateAsync(User, foundTest.Id);

            List<PublicQuestionDTO> publicQuestions = _testService.GetPublicQuestions(foundTest);

            GetPublicQuestions getPublicQuestions = new()
            {
                AttemptId = attempt.Id,
                Questions = publicQuestions
            };
            return Ok(getPublicQuestions);
        }

        [HttpGet("GetResultsById")]
        [Authorize]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetResultsById([FromQuery] string attemptId)
        {
            Attempt? attempt = await _dbContext.Attempts
                .Include(a => a.Answers)
                .ThenInclude(a => a.Question)
                .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(a => a.Id.ToString() == attemptId);
            attempt.Score = 0;
            Answer[] answers = attempt.Answers.ToArray();
            foreach (Answer answer in answers) 
            { 
                switch(answer.Question.Type)
                {
                    case "single_choice":
                        string answerId = answer.Payload;

                        if(answer.Question.AnswerOptions
                            .Where(ao => ao.IsCorrect)
                            .Any((ao) => ao.Id.ToString() == answerId))
                        {
                            attempt.Score += answer.Question.Score;
                        }

                        break;

                    case "muntiple_choice":
                        string[] answerIds = answer.Payload.Split(", ");
                        if(answer.Question.AnswerOptions.Where(ao => ao.IsCorrect).ToArray().Length != answerIds.Length)
                        {
                            break;
                        }
                        bool isFailed = false;

                        foreach (string currentAnswerId in answerIds) 
                        {
                            if (!answer.Question.AnswerOptions.Where(ao => ao.IsCorrect).Any((ao) => ao.Id.ToString() == currentAnswerId))
                            {
                                isFailed = true;
                            }
                        }
                        if (isFailed) continue;
                        attempt.Score += answer.Question.Score;
                        break;
                }
            }

            await _dbContext.SaveChangesAsync();
            return (Ok(attempt.Score));
        }

        [HttpGet("Statistics")]
        [Authorize]
        [ProducesResponseType(typeof(UserStatisticsDTO[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatistics(string testId)
        {

            Test foundTest = await _dbContext.Tests
                .Include(t => t.Attempts)
                .ThenInclude(a => a.User)
                .Include(t => t.Discipline)
                .FirstOrDefaultAsync(t => t.Id.ToString() == testId);

            List<UserStatisticsDTO> userStat = new();
            foreach (Attempt att in foundTest.Attempts)
            {
                if (att.Score != null)
                {
                    UserStatisticsDTO newStat = new();
                        newStat.TestName = foundTest.Title;
                        newStat.UserName = (await _userManager.GetClaimsAsync(att.User)).FirstOrDefault(c => c.Type == "Username")?.Value ?? att.User.Email;
                        newStat.Score = att.Score.Value;
                        newStat.Discipline = foundTest.Discipline?.Title ?? "";

                    userStat.Add(newStat);
                }
            }

            return Ok(userStat);
        }

        [HttpGet("Tests")]
        [Authorize]
        [ProducesResponseType(typeof(GetTestsDTO[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTests()
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Test[] foundTest = _dbContext.Tests.Where(t => t.AuthorUserId == userId).ToArray();

            List<GetTestsDTO> tests = new();
            foreach (Test test in foundTest)
            {
                GetTestsDTO dTO = new()
                {
                    TestId = test.Id.ToString(),
                    TestName = test.Title
                };

                tests.Add(dTO);
            }

            return Ok(tests);
        }
    }
}
