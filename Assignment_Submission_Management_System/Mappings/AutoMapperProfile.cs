using AutoMapper;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.Models;

namespace Assignment_Submission_Management_System.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Class mappings
            CreateMap<Class, ClassResponseDto>()
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.Students.Count));

            // Later you'll add other entity mappings here
        }
    }
}