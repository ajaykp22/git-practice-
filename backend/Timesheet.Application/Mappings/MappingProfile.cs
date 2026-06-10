using AutoMapper;
using Timesheet.Application.DTOs;
using Timesheet.Domain.Entities;

namespace Timesheet.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(
                dest => dest.Role,
                opt => opt.MapFrom(
                    src => src.Role.ToString()));

        CreateMap<Project, ProjectDto>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(
                    src => src.Status.ToString()));

        CreateMap<Timesheet.Domain.Entities.Timesheet,
                  TimesheetDto>()
            .ForMember(
                dest => dest.EmployeeName,
                opt => opt.MapFrom(
                    src => src.Employee.Name))

            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(
                    src => src.Status.ToString()))

            .ForMember(
                dest => dest.TotalHours,
                opt => opt.MapFrom(
                    src => src.Entries.Sum(
                        x => x.Hours)));

        CreateMap<CreateTimesheetDto,
                  TimesheetEntry>();
        CreateMap<TimesheetEntry, TimesheetEntryDto>()
            .ForMember(dest => dest.ProjectName,
                opt => opt.MapFrom(src => src.Project.ProjectName))
            .ForMember(dest => dest.Hours,
                opt => opt.MapFrom(src => src.Hours));
    }
}