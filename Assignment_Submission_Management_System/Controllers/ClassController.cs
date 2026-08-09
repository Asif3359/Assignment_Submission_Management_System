using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _classService.GetAllClassesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                return Ok(await _classService.GetClassByIdAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Class with ID {id} not found." });
            }
        }
    }
}