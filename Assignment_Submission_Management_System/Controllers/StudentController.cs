using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Authorize(Roles = "Student")]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        private readonly ISubmissionService _submissionService;
        private readonly IEnrollmentService _enrollmentService;

        public StudentController(IAssignmentService assignmentService, ISubmissionService submissionService,  IEnrollmentService enrollmentService)
        {
            _assignmentService = assignmentService;
            _submissionService = submissionService;
            _enrollmentService = enrollmentService;
        }

        private long GetStudentId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return long.Parse(idClaim);
        }

        [HttpGet("assignments")]
        public async Task<IActionResult> GetMyAssignments()
        {
            return Ok(await _assignmentService.GetPublishedAssignmentsForStudentAsync(GetStudentId()));
        }

        [HttpGet("assignments/{id}")]
        public async Task<IActionResult> GetAssignment(long id)
        {
            try
            {
                var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
                if (!assignment.IsPublished)
                    return NotFound(new { message = "Assignment not available." });

                var studentId = GetStudentId();
                var studentAssignments = await _assignmentService.GetPublishedAssignmentsForStudentAsync(studentId);
                if (!studentAssignments.Any(a => a.Id == id))
                    return NotFound(new { message = "Assignment not available for your class." });

                return Ok(assignment);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Assignment not found." });
            }
        }

        [HttpPost("submissions")]
        public async Task<IActionResult> Submit([FromBody] SubmissionCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var submission = await _submissionService.SubmitAsync(createDto, GetStudentId());
                return CreatedAtAction(nameof(GetSubmission), new { id = submission.Id }, submission);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("submissions/{id}")]
        public async Task<IActionResult> UpdateSubmission(long id, [FromBody] SubmissionUpdateDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                return Ok(await _submissionService.UpdateSubmissionAsync(id, updateDto, GetStudentId()));
            }
            catch (KeyNotFoundException) { return NotFound(new { message = "Submission not found." }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("submissions")]
        public async Task<IActionResult> GetMySubmissions()
        {
            return Ok(await _submissionService.GetSubmissionsByStudentAsync(GetStudentId()));
        }

        [HttpGet("submissions/{id}")]
        public async Task<IActionResult> GetSubmission(long id)
        {
            try
            {
                var submission = await _submissionService.GetSubmissionByIdAsync(id);
                if (submission.StudentId != GetStudentId()) return Forbid();
                return Ok(submission);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Submission not found." });
            }
        }
        
        [HttpPost("enroll")]
        public async Task<IActionResult> RequestEnrollment([FromBody] EnrollmentRequestCreateDto dto)
        {
            try
            {
                var studentId = GetStudentId();
                var result = await _enrollmentService.CreateRequestAsync(studentId, dto.ClassId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
        [HttpGet("enrollment-requests")]
        public async Task<IActionResult> GetMyEnrollmentRequests()
        {
            var studentId = GetStudentId();
            var requests = await _enrollmentService.GetRequestsByStudentAsync(studentId);
            return Ok(requests);
        }
    }
}