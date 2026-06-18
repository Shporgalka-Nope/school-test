using school_test.Data.DTO.AnswerOptionDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.AnswerOptions
{
    public interface IAnswerOptionService
    {
        public Task<ValidationResult<AnswerOption>> CreateAsync(CreateAnswerOptionDTO createAnswer, ClaimsPrincipal user);
        public Task<ValidationResult<AnswerOption>> PatchAsync(PatchAnswerOptionDTO editAnswer, ClaimsPrincipal user);
        public Task<ValidationResult<string>> DeleteAsync(string answerOptionId, ClaimsPrincipal user);
    }
}
