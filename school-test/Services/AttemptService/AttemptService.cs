using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.AttemptService
{
    public class AttemptService : IAttemptService
    {
        private ApplicationDBContext _dbContext;
        public AttemptService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Attempt> CreateAsync(ClaimsPrincipal user, Guid testId)
        {
            Attempt newAttempt = new Attempt()
            {
                TestId = testId,
                UserId = Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value),
                StartDateTime = DateTime.UtcNow
            };

            _dbContext.Attempts.Add(newAttempt);
            await _dbContext.SaveChangesAsync();
            return newAttempt;
        }
    }
}
