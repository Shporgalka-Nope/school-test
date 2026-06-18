using school_test.Data.DTO.QuestionDTO;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.Tests
{
    public interface ITestService
    {
        public Task<ValidationResult<Test>> CreateAsync(ClaimsPrincipal User, CreateTestDTO createTestDTO);
        public Task<ValidationResult<Test>> GetTestByIdAsync(string testId);
        public Task<ValidationResult<Test>> EditAsync(ClaimsPrincipal user, EditTestInfoDTO testDTO);
        public Task<ValidationResult<string>> DeleteAsync(ClaimsPrincipal user, string testId);
        public Task<ValidationResult<string>> PublishById(ClaimsPrincipal user, string testId);
        public List<GetPublishedWidgetDTO> GetPublishedWidgetData();
        public Task<Test?> FindPublishedTestAsync(string testId);
        public List<PublicQuestionDTO> GetPublicQuestions(Test test);
    }
}
