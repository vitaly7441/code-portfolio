using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Mappings;

public class TestProfile : Profile
{
    public TestProfile()
    {
        CreateMap<Test, TestDto>();
        CreateMap<TestDto, Test>()
            .ForMember(d => d.Questions, o => o.Ignore())
            .ForMember(d => d.TestStudents, o => o.Ignore())
            .ForMember(d => d.TestProjects, o => o.Ignore())
            .ForMember(d => d.Courses, o => o.Ignore())
            .ForMember(d => d.TestCourses, o => o.Ignore())
            .ForMember(d => d.TestGroups, o => o.Ignore())
            .ForMember(d => d.TestDirections, o => o.Ignore());
    }
}