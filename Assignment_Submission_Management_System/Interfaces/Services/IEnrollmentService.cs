using Assignment_Submission_Management_System.DTOs.Enrollment;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentRequestResponseDto> CreateRequestAsync(long studentId, long classId);
        Task<EnrollmentRequestResponseDto> ApproveRequestAsync(long id);
        Task<IEnumerable<EnrollmentRequestResponseDto>> GetPendingRequestsAsync();
        Task<EnrollmentRequestResponseDto> GetRequestByIdAsync(long id);
        Task<EnrollmentRequestResponseDto> UpdateRequestAsync(long id, bool isApproved);
        Task<IEnumerable<EnrollmentRequestResponseDto>> GetRequestsByStudentAsync(long studentId); 
        Task<bool> DeleteRequestAsync(long id);
    }
}