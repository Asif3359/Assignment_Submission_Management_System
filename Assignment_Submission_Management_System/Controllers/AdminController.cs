using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.DTOs.Subject;
using Assignment_Submission_Management_System.DTOs.TeacherAssignment;
using Assignment_Submission_Management_System.DTOs.User;
using Assignment_Submission_Management_System.Interfaces.Services;

namespace Assignment_Submission_Management_System.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherAssignmentService _teacherAssignmentService;
        private readonly ISubmissionService _submissionService;
        private readonly IEnrollmentService _enrollmentService;

        public AdminController(
            IUserService userService,
            IClassService classService,
            ISubjectService subjectService,
            ITeacherAssignmentService teacherAssignmentService ,
            ISubmissionService submissionService,IEnrollmentService enrollmentService)
        
        {
            _userService = userService;
            _classService = classService;
            _subjectService = subjectService;
            _teacherAssignmentService = teacherAssignmentService;
            _submissionService = submissionService;
            _enrollmentService = enrollmentService;
        }

        // ===================== USER MANAGEMENT =====================
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers() => Ok(await _userService.GetAllUsersAsync());

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUser(long id)
        {
            try
            {
                return Ok(await _userService.GetUserByIdAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var user = await _userService.CreateUserAsync(createDto);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(long id, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                return Ok(await _userService.UpdateUserAsync(id, updateDto));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var deleted = await _userService.DeleteUserAsync(id);
            if (!deleted) return NotFound(new { message = $"User with ID {id} not found." });
            return NoContent();
        }

        // ===================== CLASS MANAGEMENT (Write Only) =====================
        // Note: GET endpoints are in ClassController (public read)
        [HttpPost("classes")]
        public async Task<IActionResult> CreateClass([FromBody] ClassCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var cls = await _classService.CreateClassAsync(createDto);
            return CreatedAtAction(nameof(ClassController.GetById), "Class", new { id = cls.Id }, cls);
        }

        [HttpPut("classes/{id}")]
        public async Task<IActionResult> UpdateClass(long id, [FromBody] ClassUpdateDto updateDto)
        {
            try
            {
                return Ok(await _classService.UpdateClassAsync(id, updateDto));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Class with ID {id} not found." });
            }
        }

        [HttpDelete("classes/{id}")]
        public async Task<IActionResult> DeleteClass(long id)
        {
            var deleted = await _classService.DeleteClassAsync(id);
            if (!deleted) return NotFound(new { message = $"Class with ID {id} not found." });
            return NoContent();
        }

        // ===================== SUBJECT MANAGEMENT (Write Only) =====================
        // Note: GET endpoints are in SubjectController (public read)
        [HttpPost("subjects")]
        public async Task<IActionResult> CreateSubject([FromBody] SubjectCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var subject = await _subjectService.CreateSubjectAsync(createDto);
            return CreatedAtAction(nameof(SubjectController.GetById), "Subject", new { id = subject.Id }, subject);
        }

        [HttpPut("subjects/{id}")]
        public async Task<IActionResult> UpdateSubject(long id, [FromBody] SubjectUpdateDto updateDto)
        {
            try
            {
                return Ok(await _subjectService.UpdateSubjectAsync(id, updateDto));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Subject with ID {id} not found." });
            }
        }

        [HttpDelete("subjects/{id}")]
        public async Task<IActionResult> DeleteSubject(long id)
        {
            var deleted = await _subjectService.DeleteSubjectAsync(id);
            if (!deleted) return NotFound(new { message = $"Subject with ID {id} not found." });
            return NoContent();
        }

        // ===================== TEACHER ASSIGNMENT MANAGEMENT =====================
        [HttpPost("assign-teacher")]
        public async Task<IActionResult> AssignTeacher([FromBody] TeacherAssignmentCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                return Ok(await _teacherAssignmentService.AssignTeacherAsync(createDto));
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("teacher-assignments/{id}")]
        public async Task<IActionResult> RemoveTeacherAssignment(long id)
        {
            var deleted = await _teacherAssignmentService.RemoveAssignmentAsync(id);
            if (!deleted) return NotFound(new { message = "Teacher assignment not found." });
            return NoContent();
        }

        [HttpGet("teacher-assignments")]
        public async Task<IActionResult> GetAllTeacherAssignments()
        {
            return Ok(await _teacherAssignmentService.GetAllAssignmentsAsync());
        }

        [HttpGet("teacher-assignments/teacher/{teacherId}")]
        public async Task<IActionResult> GetTeacherAssignmentsByTeacher(long teacherId)
        {
            return Ok(await _teacherAssignmentService.GetAssignmentsByTeacherAsync(teacherId));
        }

        [HttpGet("teacher-assignments/class/{classId}")]
        public async Task<IActionResult> GetTeacherAssignmentsByClass(long classId)
        {
            return Ok(await _teacherAssignmentService.GetAssignmentsByClassAsync(classId));
        }
        
        [HttpGet("submissions")]
        public async Task<IActionResult> GetAllSubmissions()
        {
            return Ok(await _submissionService.GetAllSubmissionsAsync());
        }
        
        [HttpGet("enrollment-requests")]
        public async Task<IActionResult> GetPendingEnrollmentRequests()
        {
            return Ok(await _enrollmentService.GetPendingRequestsAsync());
        }

        [HttpPost("enrollment-requests/{id}/approve")]
        public async Task<IActionResult> ApproveEnrollmentRequest(long id)
        {
            try
            {
                var result = await _enrollmentService.ApproveRequestAsync(id);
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
        }

        [HttpDelete("enrollment-requests/{id}")]
        public async Task<IActionResult> DeleteEnrollmentRequest(long id)
        {
            var deleted = await _enrollmentService.DeleteRequestAsync(id);
            if (!deleted) return NotFound(new { message = "Request not found." });
            return NoContent();
        }
    }
}