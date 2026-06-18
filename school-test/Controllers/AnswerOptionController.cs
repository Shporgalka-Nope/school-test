using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using school_test.Data.Consts;
using school_test.Data.DTO.AnswerOptionDTO;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using school_test.Services.AnswerOptions;

namespace school_test.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AnswerOptionController : ControllerBase
    {
        private IAnswerOptionService _answerOptionService;
        public AnswerOptionController(IAnswerOptionService answerOptionService)
        {
            _answerOptionService = answerOptionService;
        }

        [HttpPost("Create")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(AnswerOption), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateAnswerOptionDTO createAnswer)
        {
            ValidationResult<AnswerOption> result = await _answerOptionService.CreateAsync(createAnswer, User);
            return result.IsSuccess ? Created(string.Empty, result.Value) : Problem(statusCode: result.StatusCode);
            
        }

        [HttpPatch("Patch")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(AnswerOption), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Patch([FromBody] PatchAnswerOptionDTO patchAnswer)
        {
            ValidationResult<AnswerOption> result = await _answerOptionService.PatchAsync(patchAnswer, User);
            return result.IsSuccess ? Ok(result.Value) : Problem(statusCode: result.StatusCode);
        }

        [HttpDelete("Delete")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromQuery] string answerOptionId)
        {
            ValidationResult<string> result = await _answerOptionService.DeleteAsync(answerOptionId, User);
            return result.IsSuccess ? Ok() : Problem(statusCode: result.StatusCode);
        }
    }
}
