using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Authorize(Roles = "Teacher")]
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        private readonly ISubmissionService _submissionService;

        public TeacherController(IAssignmentService assignmentService, ISubmissionService submissionService)
        {
            _assignmentService = assignmentService;
            _submissionService = submissionService;
        }

        private long GetTeacherId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine(idClaim);
            return long.Parse(idClaim);
        }

        // ===== ASSIGNMENT MANAGEMENT =====
        [HttpGet("assignments")]
        public async Task<IActionResult> GetMyAssignments()
        {
            return Ok(await _assignmentService.GetAssignmentsByTeacherAsync(GetTeacherId()));
        }

        [HttpGet("assignments/{id}")]
        public async Task<IActionResult> GetAssignment(long id)
        {
            try
            {
                var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
                if (assignment.TeacherId != GetTeacherId()) return Forbid();
                return Ok(assignment);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Assignment not found." });
            }
        }

        [HttpPost("assignments")]
        public async Task<IActionResult> CreateAssignment([FromBody] AssignmentCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var assignment = await _assignmentService.CreateAssignmentAsync(createDto, GetTeacherId());
                return CreatedAtAction(nameof(GetAssignment), new { id = assignment.Id }, assignment);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("assignments/{id}")]
        public async Task<IActionResult> UpdateAssignment(long id, [FromBody] AssignmentUpdateDto updateDto)
        {
            try
            {
                return Ok(await _assignmentService.UpdateAssignmentAsync(id, updateDto, GetTeacherId()));
            }
            catch (KeyNotFoundException) { return NotFound(new { message = "Assignment not found." }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }

        [HttpDelete("assignments/{id}")]
        public async Task<IActionResult> DeleteAssignment(long id)
        {
            try
            {
                var deleted = await _assignmentService.DeleteAssignmentAsync(id, GetTeacherId());
                return deleted ? NoContent() : NotFound(new { message = "Assignment not found." });
            }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }

        [HttpPatch("assignments/{id}/publish")]
        public async Task<IActionResult> PublishAssignment(long id)
        {
            try
            {
                var result = await _assignmentService.PublishAssignmentAsync(id, GetTeacherId());
                return result ? Ok(new { message = "Assignment published successfully." }) : NotFound(new { message = "Assignment not found." });
            }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }

        [HttpPatch("assignments/{id}/unpublish")]
        public async Task<IActionResult> UnpublishAssignment(long id)
        {
            try
            {
                var result = await _assignmentService.UnpublishAssignmentAsync(id, GetTeacherId());
                return result ? Ok(new { message = "Assignment unpublished." }) : NotFound(new { message = "Assignment not found." });
            }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }

        // ===== SUBMISSION MANAGEMENT =====
        [HttpGet("assignments/{assignmentId}/submissions")]
        public async Task<IActionResult> GetSubmissionsForAssignment(long assignmentId)
        {
            try
            {
                return Ok(await _submissionService.GetSubmissionsByAssignmentAsync(assignmentId, GetTeacherId()));
            }
            catch (KeyNotFoundException) { return NotFound(new { message = "Assignment not found." }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }

        [HttpPost("submissions/grade")]
        public async Task<IActionResult> GradeSubmission([FromBody] SubmissionGradeDto gradeDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                return Ok(await _submissionService.GradeSubmissionAsync(gradeDto, GetTeacherId()));
            }
            catch (KeyNotFoundException) { return NotFound(new { message = "Submission not found." }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("submissions/{id}")]
        public async Task<IActionResult> GetSubmission(long id)
        {
            try
            {
                var submission = await _submissionService.GetSubmissionByIdAsync(id);
                var assignment = await _assignmentService.GetAssignmentByIdAsync(submission.AssignmentId);
                if (assignment.TeacherId != GetTeacherId()) return Forbid();
                return Ok(submission);
            }
            catch (KeyNotFoundException) { return NotFound(new { message = "Submission not found." }); }
        }
    }
}