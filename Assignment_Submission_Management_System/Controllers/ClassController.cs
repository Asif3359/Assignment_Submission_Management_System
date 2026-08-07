using Microsoft.AspNetCore.Mvc;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        // GET: api/class
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var classes = await _classService.GetAllClassesAsync();
            return Ok(classes);
        }

        // GET: api/class/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var classDto = await _classService.GetClassByIdAsync(id);
                return Ok(classDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Class with ID {id} not found" });
            }
        }

        // POST: api/class
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClassCreateDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var classDto = await _classService.CreateClassAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = classDto.Id }, classDto);
        }

        // PUT: api/class/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] ClassUpdateDto updateDto)
        {
            try
            {
                var classDto = await _classService.UpdateClassAsync(id, updateDto);
                return Ok(classDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Class with ID {id} not found" });
            }
        }

        // DELETE: api/class/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _classService.DeleteClassAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Class with ID {id} not found" });

            return NoContent();
        }
    }
}