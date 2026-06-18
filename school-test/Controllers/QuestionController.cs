using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.DTO.QuestionDTO;
using school_test.Data.ReturnValues;
using school_test.Models;
using school_test.Services.Questions;
using System.Security.Claims;

namespace school_test.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class QuestionController : ControllerBase
    {
        private IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost("Create")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(Question),StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateQuestionDTO createQuestionDTO)
        {
            ValidationResult<Question> result = await _questionService.CreateAsync(createQuestionDTO, User);
            return result.IsSuccess ? Created(string.Empty, result.Value) : Problem(statusCode: result.StatusCode);
        }

        [HttpPatch("Patch")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(Question), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Patch([FromBody] PatchQuestionDTO patchQuestionDTO)
        {
            ValidationResult<Question> result = await _questionService.PatchAsync(User, patchQuestionDTO);
            return result.IsSuccess ? Ok(result.Value) : Problem(statusCode: result.StatusCode);
        }

        [HttpDelete("Delete")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromQuery] string questionId)
        {
            ValidationResult<string> result = await _questionService.DeleteAsync(User, questionId);
            return result.IsSuccess ? NoContent() : Problem(statusCode: result.StatusCode);
        }

        [HttpGet("GetAnswersForQuestion")]
        [Authorize(Policy = SecurityPolicyNamesConsts.onlyTeacherAndAdmin)]
        [ProducesResponseType(typeof(AnswerOption[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAnswers([FromQuery] string questionId)
        {
            ValidationResult<AnswerOption[]> result = await _questionService.GetAllAnswerOptionsAsync(questionId);
            return result.IsSuccess ? Ok(result.Value) : NotFound();
        }
    }
}
