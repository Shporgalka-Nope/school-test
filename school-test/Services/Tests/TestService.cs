using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using school_test.Data;
using school_test.Data.DTO;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace school_test.Services.Tests
{
    public class TestService : ITestService
    {
        private ApplicationDBContext _dbContext;
        public TestService(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<ValidationResult<Test>> CreateAsync(ClaimsPrincipal user, CreateTestDTO createTestDTO)
        {
            if (Guid.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userGuid))
            {
                Discipline? foundDiscipline = null;
                if (createTestDTO.DisciplineId != null
                    && Guid.TryParse(createTestDTO.DisciplineId, out Guid disciplineGuid))
                {
                    foundDiscipline = await _dbContext.Disciplines.FirstOrDefaultAsync(
                        d => d.Id.ToString() == createTestDTO.DisciplineId);
                }
                
                Test newTest = new()
                {
                    Title = createTestDTO.Title,
                    Description = createTestDTO.Description,
                    IsPublished = false,
                    CreationDate = DateTime.UtcNow,
                    AuthorUserId = userGuid,
                    DisciplineId = foundDiscipline?.Id,
                };

                _dbContext.Tests.Add(newTest);
                _dbContext.SaveChanges();
                return ValidationResult<Test>.Success(newTest);
            }
            return ValidationResult<Test>.Failed(string.Empty, StatusCodes.Status400BadRequest);
        }
        public async Task<ValidationResult<Test>> GetTestByIdAsync(string testId)
        {
            Test? foundTest = await _dbContext.Tests.Include(t => t.Questions).ThenInclude(q => q.AnswerOptions).FirstOrDefaultAsync(t => t.Id.ToString() == testId);
            return foundTest == null ? ValidationResult<Test>.Failed(string.Empty, StatusCodes.Status404NotFound)
                : ValidationResult<Test>.Success(foundTest);
        }
        public async Task<ValidationResult<Test>> EditAsync(ClaimsPrincipal user, EditTestInfoDTO testDTO)
        {
            Test? foundTest = await _dbContext.Tests
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t => t.Id.ToString() == testDTO.TestId);
            if(foundTest == null) return ValidationResult<Test>.Failed(string.Empty, StatusCodes.Status404NotFound);
            if(foundTest.IsPublished 
                || foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!)) 
                return ValidationResult<Test>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            bool guidParseResult = Guid.TryParse(testDTO.DisciplineId, out Guid disciplineGuid);

            foundTest.Title = testDTO.Title;
            foundTest.Description = testDTO.Description;
            foundTest.DisciplineId = guidParseResult ? disciplineGuid : null;

            await _dbContext.SaveChangesAsync();
            return ValidationResult<Test>.Success(foundTest);
        }
        public async Task<ValidationResult<string>> DeleteAsync(ClaimsPrincipal user, string testId)
        {
            Test? foundTest = await _dbContext.Tests
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t => t.Id.ToString() == testId);
            if (foundTest == null) return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status404NotFound);
            if (foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!))
                return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status403Forbidden);
            
            _dbContext.Tests.Remove(foundTest);
            await _dbContext.SaveChangesAsync();
            return ValidationResult<string>.Success(string.Empty);
        }
        public async Task<ValidationResult<string>> PublishById(ClaimsPrincipal user, string testId)
        {
            Test? foundTest = await _dbContext.Tests
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t => t.Id.ToString() == testId);
            if (foundTest == null) return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status404NotFound);
            if (foundTest.AuthorUserId != Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!))
                return ValidationResult<string>.Failed(string.Empty, StatusCodes.Status403Forbidden);

            foundTest.IsPublished = true;
            foundTest.PublicationDate = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return ValidationResult<string>.Success(string.Empty);
        }
        public List<GetPublishedWidgetDTO> GetPublishedWidgetData()
        {
            Test[] publicTests = _dbContext.Tests
                .Include(t => t.AuthorUser)
                .Include(t => t.Questions)
                .Include(t => t.Discipline)
                .Where(t => t.IsPublished)
                .ToArray();
            List<GetPublishedWidgetDTO> dtoList = new List<GetPublishedWidgetDTO>();
            foreach(Test t in publicTests)
            {
                GetPublishedWidgetDTO newDTO = new(t);
                dtoList.Add(newDTO);
            }
            return dtoList;
        }
        public async Task<Test?> FindPublishedTestAsync(string testId)
        {
            Test? foundTest = await _dbContext.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(t => t.Id.ToString() == testId);
            if (foundTest == null || foundTest.IsPublished == false) return null;
            return foundTest;
        }
        public List<PublicQuestionDTO> GetPublicQuestions(Test test)
        {
            List<PublicQuestionDTO> publicQuestions = new List<PublicQuestionDTO>();
            foreach(Question q in test.Questions)
            {
                PublicQuestionDTO question = new(q);
                publicQuestions.Add(question);
            }
            return publicQuestions;
        }
    }
}
