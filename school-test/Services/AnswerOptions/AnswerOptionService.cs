using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using school_test.Data;
using school_test.Data.DTO.AnswerOptionDTO;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.AnswerOptions
{
    public class AnswerOptionService : IAnswerOptionService
    {
        private ApplicationDBContext _dbContext;

        public AnswerOptionService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ValidationResult<AnswerOption>> CreateAsync(CreateAnswerOptionDTO createAnswer, ClaimsPrincipal user)
        {
            Question? foundQuestion = _dbContext.Questions
                .Include(q => q.Test)
                .FirstOrDefault(q => q.Id.ToString() == createAnswer.QuestionId);
            if(foundQuestion == null) return ValidationResult<AnswerOption>.Failed(string.Empty, StatusCodes.Status404NotFound);
            Test test = foundQuestion.Test;
            if(test.IsPublished 
                || test.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!)) 
                return ValidationResult<AnswerOption>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            AnswerOption newAnswer = new()
            {
                QuestionId = foundQuestion.Id,
                Payload = createAnswer.Payload,
                Type = createAnswer.Type,
                IsCorrect = createAnswer.IsCorrect
            };

            await _dbContext.AnswerOptions.AddAsync(newAnswer);
            await _dbContext.SaveChangesAsync();
            return ValidationResult<AnswerOption>.Success(newAnswer);
        }
        public async Task<ValidationResult<AnswerOption>> PatchAsync(PatchAnswerOptionDTO editAnswer, ClaimsPrincipal user)
        {
            AnswerOption? foundAnswer = await _dbContext.AnswerOptions
                .Include(a => a.Question)
                .ThenInclude(q => q.Test)
                .FirstOrDefaultAsync(a => a.Id.ToString() == editAnswer.AnswerOptionId);
            if (foundAnswer == null) return ValidationResult<AnswerOption>.Failed(string.Empty, StatusCodes.Status404NotFound);
            Test foundTest = foundAnswer.Question.Test;
            if (foundTest.IsPublished
                && foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!))
                return ValidationResult<AnswerOption>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            foundAnswer.Payload = editAnswer.Payload;
            foundAnswer.IsCorrect = editAnswer.IsCorrect;

            await _dbContext.SaveChangesAsync();
            return ValidationResult<AnswerOption>.Success(foundAnswer);
        }
        public async Task<ValidationResult<string>> DeleteAsync(string answerOptionId, ClaimsPrincipal user)
        {
            AnswerOption? foundAnswer = await _dbContext.AnswerOptions
                .Include(a => a.Question)
                .ThenInclude(q => q.Test)
                .FirstOrDefaultAsync(a => a.Id.ToString() == answerOptionId);
            if (foundAnswer == null) return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status404NotFound);
            Test foundTest = foundAnswer.Question.Test;
            if (foundTest.IsPublished
                || foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!))
                return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            _dbContext.AnswerOptions.Remove(foundAnswer);
            await _dbContext.SaveChangesAsync();
            return ValidationResult<string>.Success(string.Empty);
        }
    }
}
