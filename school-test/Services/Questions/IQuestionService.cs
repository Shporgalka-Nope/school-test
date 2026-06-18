using school_test.Data.DTO.QuestionDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.Questions
{
    public interface IQuestionService
    {
        public Task<ValidationResult<Question>> CreateAsync(CreateQuestionDTO createQuestionDTO, ClaimsPrincipal user);
        public Task<ValidationResult<Question>> PatchAsync(ClaimsPrincipal user, PatchQuestionDTO patchQuestionDTO);
        public Task<ValidationResult<string>> DeleteAsync(ClaimsPrincipal user, string questionId);
        public Task<ValidationResult<AnswerOption[]>> GetAllAnswerOptionsAsync(string questionId);
    }
}
