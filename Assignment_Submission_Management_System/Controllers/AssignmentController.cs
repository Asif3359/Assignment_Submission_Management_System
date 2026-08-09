using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPublishedAssignments()
        {
            return Ok(await _assignmentService.GetPublishedAssignmentsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssignmentById(long id)
        {
            try
            {
                return Ok(await _assignmentService.GetAssignmentByIdAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Assignment not found." });
            }
        }
    }
}