using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.Questions
{
    public class QuestionService: IQuestionService
    {
        private ApplicationDBContext _dbContext;
        public QuestionService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ValidationResult<Question>> CreateAsync(CreateQuestionDTO createQuestionDTO, ClaimsPrincipal user)
        {
            Test? foundTest = await _dbContext.Tests.FirstOrDefaultAsync(t => t.Id == createQuestionDTO.TestId);
            if(foundTest == null) return ValidationResult<Question>.Failed(string.Empty, StatusCodes.Status404NotFound);
            if (foundTest.IsPublished
                || foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!)
                ) return ValidationResult<Question>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            Question newQuestion = new()
            {
                Title = createQuestionDTO.Title,
                Order = createQuestionDTO.Order,
                Description = createQuestionDTO.Description?.Trim(),
                Score = createQuestionDTO.Score,
                Type = createQuestionDTO.Type,
                TestId = createQuestionDTO.TestId,
            };

            await _dbContext.Questions.AddAsync(newQuestion);
            await _dbContext.SaveChangesAsync();
            return ValidationResult<Question>.Success(newQuestion);
        }
        public async Task<ValidationResult<Question>> PatchAsync(ClaimsPrincipal user, PatchQuestionDTO patchQuestionDTO)
        {
            Question? foundQuestion = _dbContext.Questions
                .Include(q => q.Test)
                .FirstOrDefault(q => q.Id.ToString() == patchQuestionDTO.QuestionId);
            if(foundQuestion == null) return ValidationResult<Question>.Failed(string.Empty, StatusCodes.Status404NotFound);

            Test foundTest = foundQuestion.Test;
            if (foundTest.IsPublished
                || foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!)
                ) return ValidationResult<Question>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            foundQuestion.Title = patchQuestionDTO.Title;
            foundQuestion.Description = patchQuestionDTO.Description;
            foundQuestion.Score = patchQuestionDTO.Score;
            foundQuestion.Type = patchQuestionDTO.Type;
            await _dbContext.SaveChangesAsync();
            return ValidationResult<Question>.Success(foundQuestion);
        }
        public async Task<ValidationResult<string>> DeleteAsync(ClaimsPrincipal user, string questionId)
        {
            Question? foundQuestion = _dbContext.Questions
                .Include(q => q.Test)
                .FirstOrDefault(q => q.Id.ToString() == questionId);
            if (foundQuestion == null) return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status404NotFound);

            Test foundTest = foundQuestion.Test;
            if (foundTest.IsPublished
                || foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!)
                ) return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            _dbContext.Questions.Remove(foundQuestion);
            await _dbContext.SaveChangesAsync();
            return ValidationResult<string>.Success(string.Empty);
        }
        public async Task<ValidationResult<AnswerOption[]>> GetAllAnswerOptionsAsync(string questionId)
        {
            Question? foundQuestion = await _dbContext.Questions.FirstOrDefaultAsync(q => q.Id.ToString() == questionId);
            return foundQuestion == null ? ValidationResult<AnswerOption[]>.Failed(string.Empty, StatusCodes.Status404NotFound) 
                : ValidationResult<AnswerOption[]>.Success([.. foundQuestion.AnswerOptions]);
        }
    }
}
