using Assignment_Submission_Management_System.DTOs.Assignment;
using AutoMapper;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.DTOs.Subject;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.DTOs.TeacherAssignment;
using Assignment_Submission_Management_System.DTOs.User;
using Assignment_Submission_Management_System.Models;

namespace Assignment_Submission_Management_System.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Class mapping: StudentCount = number of StudentClass entries (each student appears once)
            CreateMap<Class, ClassResponseDto>()
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.StudentClasses.Count));

            CreateMap<Subject, SubjectResponseDto>();

            CreateMap<Assignment, AssignmentResponseDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.Name))
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.Name))
                .ForMember(dest => dest.SubmissionCount, opt => opt.MapFrom(src => src.Submissions.Count))
                .ForMember(dest => dest.IsDeadlinePassed, opt => opt.MapFrom(src => DateTime.UtcNow > src.Deadline));

            CreateMap<TeacherAssignment, TeacherAssignmentResponseDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.Name))
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.Name));

            // User mapping: map to lists of class IDs and names
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.ClassIds, opt => opt.MapFrom(src => src.StudentClasses.Select(sc => sc.ClassId).ToList()))
                .ForMember(dest => dest.ClassNames, opt => opt.MapFrom(src => src.StudentClasses.Select(sc => sc.Class.Name).ToList()));

            CreateMap<Submission, SubmissionResponseDto>()
                .ForMember(dest => dest.AssignmentTitle, opt => opt.MapFrom(src => src.Assignment.Title))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));
            
            CreateMap<EnrollmentRequest, EnrollmentRequestResponseDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name))
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name));
        }
    }
}