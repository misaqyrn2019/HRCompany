using AutoMapper;
using HRCompany.Application.DTOs.Login;
using HRCompany.Application.DTOs.Calendar;
using HRCompany.Application.DTOs.City;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.DTOs.PeriodeDate;
using HRCompany.Application.DTOs.Personnel;
using HRCompany.Application.DTOs.Province;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.DTOs.UserRule;
using HRCompany.Application.DTOs.Verify;
using HRCompany.Domain.Models;
using HRCompany.Domain.Services;

namespace HRCompany.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Province
            CreateMap<Province, IProvinceDto>().ReverseMap();
            CreateMap<Province, CreateProvinceDto>().ReverseMap();
            CreateMap<Province, ProvinceDto>().ReverseMap();
            CreateMap<Province, UpdateProvinceDto>().ReverseMap();
            CreateMap<Province, DeleteProvinceDto>().ReverseMap();
            #endregion

            #region InOutTime
            CreateMap<InOutTime, IInOutTimeDto>().ReverseMap();
            CreateMap<InOutTime, CreateInOutTimeDto>().ReverseMap();
            CreateMap<InOutTime, InOutTimeDto>()
                .ForMember(d => d.WorkDate, o => o.MapFrom(s => s.DateTime.HasValue
                    ? (DateTime?)AttendanceTypeCalculator.GetWorkDate(s.DateTime.Value, s.IdPersonnelNavigation == null ? null : s.IdPersonnelNavigation.IdUserRuleNavigation)
                    : null))
                .ForMember(d => d.PersonnelName, o => o.MapFrom(s => s.IdPersonnelNavigation == null
                    ? null
                    : (s.IdPersonnelNavigation.Name + " " + s.IdPersonnelNavigation.Family).Trim()));
            CreateMap<InOutTime, UpdateInOutTimeDto>().ReverseMap();
            CreateMap<InOutTime, DeleteInOutTimeDto>().ReverseMap();
            #endregion

            #region UserRule
            CreateMap<UserRule, IUserRuleDto>().ReverseMap();
            CreateMap<UserRule, CreateUserRuleDto>().ReverseMap();
            CreateMap<UserRule, UserRuleDto>().ReverseMap();
            CreateMap<UserRule, UpdateUserRuleDto>().ReverseMap();
            CreateMap<UserRule, DeleteUserRuleDto>().ReverseMap();
            #endregion

            #region PeriodeDate
            CreateMap<PeriodeDate, IPeriodeDateDto>().ReverseMap();
            CreateMap<PeriodeDate, CreatePeriodeDateDto>().ReverseMap();
            CreateMap<PeriodeDate, PeriodeDateDto>().ReverseMap();
            CreateMap<PeriodeDate, UpdatePeriodeDateDto>().ReverseMap();
            CreateMap<PeriodeDate, DeletePeriodeDateDto>().ReverseMap();
            #endregion

            #region Group
            CreateMap<Group, IGroupDto>().ReverseMap();
            CreateMap<Group, CreateGroupDto>().ReverseMap();
            CreateMap<Group, GroupDto>().ReverseMap();
            CreateMap<Group, UpdateGroupDto>().ReverseMap();
            CreateMap<Group, DeleteGroupDto>().ReverseMap();
            #endregion

            #region Verify
            CreateMap<Verify, IVerifyDto>().ReverseMap();
            CreateMap<Verify, CreateVerifyDto>().ReverseMap();
            CreateMap<Verify, VerifyDto>().ReverseMap();
            CreateMap<Verify, UpdateVerifyDto>().ReverseMap();
            CreateMap<Verify, DeleteVerifyDto>().ReverseMap();
            #endregion

            #region TypeLeaveRequest
            CreateMap<TypeLeaveRequest, ITypeLeaveRequestDto>().ReverseMap();
            CreateMap<TypeLeaveRequest, CreateTypeLeaveRequestDto>().ReverseMap();
            CreateMap<TypeLeaveRequest, TypeLeaveRequestDto>().ReverseMap();
            CreateMap<TypeLeaveRequest, UpdateTypeLeaveRequestDto>().ReverseMap();
            CreateMap<TypeLeaveRequest, DeleteTypeLeaveRequestDto>().ReverseMap();
            #endregion

            #region City
            CreateMap<City, ICityDto>().ReverseMap();
            CreateMap<City, CreateCityDto>().ReverseMap();
            CreateMap<City, CityDto>().ReverseMap();
            CreateMap<City, UpdateCityDto>().ReverseMap();
            CreateMap<City, DeleteCityDto>().ReverseMap();
            #endregion

            //CreateMap<RefreshToken, TokenDto>().ReverseMap();
            CreateMap<RefreshToken, RefreshTokenDto>().ReverseMap();

            #region Personnel
            CreateMap<Personnel, LoginPersonnelDto>().ReverseMap();
            #endregion

            #region Calendar
            CreateMap<Calendar, ICalendarDto>().ReverseMap();
            CreateMap<Calendar, CreateCalendarDto>().ReverseMap();
            CreateMap<Calendar, CalendarDto>().ReverseMap();
            CreateMap<Calendar, UpdateCalendarDto>().ReverseMap();
            CreateMap<Calendar, DeleteCalendarDto>().ReverseMap();
            #endregion
        }
    }
}
