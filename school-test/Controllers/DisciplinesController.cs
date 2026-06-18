using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.DTO.Disciplines;
using school_test.Data.ReturnValues;
using school_test.Models;

namespace school_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class DisciplinesController : ControllerBase
    {
        private ApplicationDBContext _dbContext;

        public DisciplinesController(ApplicationDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        [HttpPost("Create")]
        [Authorize]
        [ProducesResponseType(typeof(Discipline), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateDisciplineDTO createData)
        {
            Discipline newDiscipline = new()
            {
                Title = createData.Name
            };
            await _dbContext.Disciplines.AddAsync(newDiscipline);
            await _dbContext.SaveChangesAsync();
            return Created(string.Empty, newDiscipline);
        }

        [HttpGet("Get")]
        [Authorize]
        [ProducesResponseType(typeof(Discipline[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll() => Ok(await _dbContext.Disciplines.ToArrayAsync());

        [HttpPatch("Patch")]
        [Authorize]
        [ProducesResponseType(typeof(Discipline), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Patch(PatchDisciplineDTO patchData)
        {

            Discipline? foundDiscipline = await _dbContext.Disciplines.FirstOrDefaultAsync(d => d.Id.ToString() == patchData.DisciplineId);
            if (foundDiscipline == null) return NotFound();

            foundDiscipline.Title = patchData.Name;
            await _dbContext.SaveChangesAsync();
            return Ok(foundDiscipline);
        }

        [HttpDelete("Delete")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(string disciplineId)
        {

            Discipline? foundDiscipline = await _dbContext.Disciplines.Include(d => d.Tests).FirstOrDefaultAsync(d => d.Id.ToString() == disciplineId);
            if (foundDiscipline == null) return NotFound();

            _dbContext.Tests.RemoveRange(foundDiscipline.Tests);
            _dbContext.Disciplines.Remove(foundDiscipline);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
