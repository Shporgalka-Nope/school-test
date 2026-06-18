using school_test.Models;
using System.Security.Claims;

namespace school_test.Services.AttemptService
{
    public interface IAttemptService
    {
        public Task<Attempt> CreateAsync(ClaimsPrincipal user, Guid testId);
    }
}
