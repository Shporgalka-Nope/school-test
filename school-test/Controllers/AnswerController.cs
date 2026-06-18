using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.DTO.AnswerDTO;
using school_test.Data.DTO.TestDTO;
using school_test.Data.ReturnValues;
using school_test.Models;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class AnswerController : ControllerBase
    {
        private ApplicationDBContext _dbContext;
        public AnswerController(ApplicationDBContext applicationDBContext)
        {
            _dbContext = applicationDBContext;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<IActionResult> CreateAnswer([FromBody] CreateAnswerDTO dto)
        {
            Answer newAnswer = new()
            {
                AttemptId = dto.AttemptId,
                QuestionId = dto.QuestionId,
                Payload = dto.Payload,
            };    

            _dbContext.Answers.Add(newAnswer);
            await _dbContext.SaveChangesAsync();

            return Created();
        }
    }
}
