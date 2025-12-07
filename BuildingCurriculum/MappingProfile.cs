using AutoMapper;
using BCBL;
using BCDAL;
using BCDB;
using BuildingCurriculum.DTO;
using System;

namespace BuildingCurriculum
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			// Add as many of these lines as you need to map your objects
			CreateMap<APP_BuildingCurriculumStudent, BuildingCurriculumStudentDTO>();
			CreateMap<APP_BuildingCurriculumTime, BuildingCurriculumTimeDTO>().ReverseMap();
		
			CreateMap<APP_BuildingCurriculumDay, BuildingCurriculumDayDTO>();
			
            CreateMap<APP_BuildingCurriculumDay, BuildingCurriculumDayDTO>().ReverseMap();

            CreateMap<APP_BuildingCurriculumPurposeStudies, BuildingCurriculumPurposeStudiesDTO>().ReverseMap();


			CreateMap<APP_BuildingCurriculumCourse, BuildingCurriculumCourseDTO>().ReverseMap();

			CreateMap<APP_Course, CourseDTO>().ReverseMap();
			//CreateMap<CourseDTO, APP_Course>();


			CreateMap<APP_BuildingCurriculumRestrictions, BuildingCurriculumRestrictionsDTO>().ReverseMap();
			CreateMap<APP_BuildingCurriculum, BuildingCurriculumDTO>().ReverseMap();

			CreateMap<APP_DraftBuildingCurriculumStudent, DraftBuildingCurriculumStudentDTO>().ReverseMap();
			CreateMap<APP_BuildingCurriculumStudent, BuildingCurriculumStudentDTO>().ReverseMap();
			CreateMap<T_Field, FieldDTO>().ReverseMap();
			CreateMap<APP_BuildingCurriculumContents, BuildingCurriculumContentsDTO>().ReverseMap();

			//CreateMap<APP_TaskScheduling, TaskSchedulingDTO>().ReverseMap();
			CreateMap<APP_TypesOfTime, TypesOfTimeDTO>().ReverseMap();
			CreateMap<APP_GeneralRestrictions, GeneralRestrictionsDTO>().ReverseMap();
			CreateMap<SEC_UserRole, UserRoleDTO>().ReverseMap();
			CreateMap<SEC_Role, RoleDTO>().ReverseMap();




            CreateMap<T_CourseField, CourseFieldDTO>();
			CreateMap<T_RestrictionType, RestrictionTypeDTO>();
			CreateMap<APP_GroupSemesterPerCourse, GroupSemesterPerCourseDTO>();
            CreateMap<GroupSemesterPerCourseDTO, APP_GroupSemesterPerCourse>();

            CreateMap<APP_Profession, ProfessionDTO>().ReverseMap();
			CreateMap<APP_BuildingCurriculumTypeLearn, BuildingCurriculumTypeLearnDTO>().ReverseMap();


            CreateMap<APP_CourseConditionRestriction, CourseConditionRestrictionDTO>().ReverseMap();
            CreateMap<APP_CourseRestrictions, CourseRestrictionDTO>().ReverseMap();
            CreateMap<APP_MeetingTimes,MeetingTimesDTO>().ReverseMap();
            CreateMap<APP_EventsAndVacations, EventsAndVacationsDTO>().ReverseMap();
            CreateMap<T_EventsType, EventsTypeDTO>().ReverseMap();


            CreateMap<APP_Template,TemplateDTO>().ReverseMap();
            CreateMap<APP_Address, AddressDTO>().ReverseMap();
            CreateMap<TAB_Street, StreetDTO>();
            CreateMap<TAB_City, CityDTO>();
            CreateMap< CityDTO, TAB_City>();
            CreateMap<APP_Location,LocationDTO>().ReverseMap();
			CreateMap<APP_LimitationCourses, LimitationCoursesDTO>().ReverseMap();
			CreateMap<APP_Mail, MailDTO>().ReverseMap();
			CreateMap<APP_MailDocument, MailDocumentDTO>().ReverseMap();
			CreateMap<APP_MailCoursePerGroup, MailCoursePerGroupDTO>().ReverseMap();
			CreateMap<TAB_PurposeStudies, PurposeStudiesDTO>().ReverseMap();
            CreateMap<T_Days, DaysDTO>().ReverseMap();
            CreateMap<T_LearningStyle, LearningStyleDTO>();
            CreateMap<Tab_LearningContents, LearningContentsDTO>();
            CreateMap<APP_BuildingCurriculumCourseTimes, BuildingCurriculumCourseTimesDTO>().ReverseMap();


            CreateMap<APP_Action, ActionDTO>().ReverseMap();
			CreateMap<App_ScheduledTask, ScheduledTaskDTO>().ReverseMap();
			CreateMap<APP_UserPerSchool, UserPerSchoolDTO>().ReverseMap();

			CreateMap<App_RegistrantRestrictions, RegistrantRestrictionsDTO>().ReverseMap();
			CreateMap<App_RegistrantCities, RegistrantCitiesDTO>().ReverseMap();
			CreateMap<App_RegistrantDocuments, RegistrantDocumentsDTO>().ReverseMap();
			CreateMap<AAA_Flight, AAAFlightModel>().ReverseMap();
			CreateMap<AAAPackage, AAAPackageModel>().ReverseMap();








			// Add as many of these lines as you need to map your objects
			CreateMap<APP_BuildingCurriculumStudent, BuildingCurriculumStudentDTO>();
                CreateMap<APP_RestrictionsCode, RestrictionsCodeDTO>().ForMember(c => c.RestCodeID, opt => opt.MapFrom(src => src.RestCodeID))
                .ForMember(c => c.CodeId2, opt => opt.MapFrom(src => src.CodeId2))
                .ForMember(c => c.CodeId1, opt => opt.MapFrom(src => src.CodeId1))
                .ForMember(c => c.schoolID, opt => opt.MapFrom(src => src.schoolID))
                .ForMember(c => c.conditionID, opt => opt.MapFrom(src => src.conditionID));

		}
	}
}