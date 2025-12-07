using AutoMapper;
using BCBL;
using BCDAL;
using BCDB;
using BuildingCurriculum;

var builder = WebApplication.CreateBuilder(args);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add services to the container.

builder.Services.AddControllers();
var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new MappingProfile());
});
builder.Services.AddCors(p => p.AddPolicy("corsapp", builder =>
{
    builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
}));
IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);
//BL
builder.Services.AddScoped<BuildingCurriculumDayService>();
builder.Services.AddScoped<BuildingCurriculumPurposeStudiesService>();
builder.Services.AddScoped<BuildingCurriculumCourseService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<BuildingCurriculumRestrictionsService>();
builder.Services.AddScoped<BuildingCurriculumService>();
builder.Services.AddScoped<DraftBuildingCurriculumStudentService>();
builder.Services.AddScoped<BuildingCurriculumStudentService>();
builder.Services.AddScoped<FieldService>();
builder.Services.AddScoped<BuildingCurriculumContentsService>();
builder.Services.AddScoped<MainService>();
builder.Services.AddScoped<GroupSemesterPerCourseService>();
builder.Services.AddScoped<ProfessionService>();
builder.Services.AddScoped<BuildingCurriculumTypeLearnService>();
builder.Services.AddScoped<CourseConditionRestrictionService>();
builder.Services.AddScoped<CourseRestrictionService>();
builder.Services.AddScoped<MeetingTimesService>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<AddressService>();
builder.Services.AddScoped<TemplateService>();
builder.Services.AddScoped<TimeService>();
builder.Services.AddScoped<EventsAndVacationsService>();
builder.Services.AddScoped<TaskSchedulingService>();
builder.Services.AddScoped<GeneralRestrictionsService>();
builder.Services.AddScoped<LimitationCoursesService>();
builder.Services.AddScoped<MailService>();
builder.Services.AddScoped<MailDocumentService>();
builder.Services.AddScoped<MailCoursePerGroupService>();
builder.Services.AddScoped<UserRoleService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<EventsTypeService>();
builder.Services.AddScoped<PurposeStudiesService>();
builder.Services.AddScoped<LearningStyleService>();
builder.Services.AddScoped<LearningContentsService>();
builder.Services.AddScoped<ActionService>();
builder.Services.AddScoped<TaskSchedulingService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DaysService>();
builder.Services.AddScoped<BuildingCurriculumCourseTimesService>();
builder.Services.AddScoped<RegistrantRestrictionsService>();
builder.Services.AddScoped<RegistrantCitiesService>();
builder.Services.AddScoped<RegistrantDocumentsService>();
builder.Services.AddScoped<AAAFlightService>();
builder.Services.AddScoped<AAAPackageService>();












//builder.Services.AddScoped<AddressService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(p => p.AddPolicy("corsapp", builder =>
{
    builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
}));
//DAL
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumStudent>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumDay>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumTime>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumCourse>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Course>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumRestrictions>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculum>>();
//builder.Services.AddScoped<BCDAL.BaseRepository<APP_TaskScheduling>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_TypesOfTime>>();
builder.Services.AddScoped<BCDAL.BaseRepository<SEC_UserRole>>();
builder.Services.AddScoped<BCDAL.BaseRepository<SEC_Role>>();


//builder.Services.AddAutoMapper(typeof(mapping));
builder.Services.AddDbContext<BCDAL.DataContext>();
//var app = builder.Build();

// Configure the HTTP request pipeline.
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Address>>();
builder.Services.AddScoped<BCDAL.BaseRepository<TAB_Street>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumPurposeStudies>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumTypeLearn>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_CourseConditionRestriction>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_CourseRestrictions>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_GeneralRestrictions>>();





builder.Services.AddScoped<BCDAL.BaseRepository<T_CourseField>>();
builder.Services.AddScoped<BCDAL.BaseRepository<T_RestrictionType>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_MeetingTimes>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Template>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Location>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumContents>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_DraftBuildingCurriculumStudent>>();
builder.Services.AddScoped<BCDAL.BaseRepository<T_Field>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_GroupSemesterPerCourse>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Profession>>();
builder.Services.AddScoped<BCDAL.BaseRepository<TAB_City>>();

builder.Services.AddScoped<BCDAL.BaseRepository<APP_EventsAndVacations>>();
builder.Services.AddScoped<BCDAL.BaseRepository<T_EventsType>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_LimitationCourses>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Mail>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_MailDocument>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_MailCoursePerGroup>>();
builder.Services.AddScoped<BCDAL.BaseRepository<TAB_PurposeStudies>>();
builder.Services.AddScoped<BCDAL.BaseRepository<T_LearningStyle>>();
builder.Services.AddScoped<BCDAL.BaseRepository<T_Days>>();

builder.Services.AddScoped<BCDAL.BaseRepository<Tab_LearningContents>>();


builder.Services.AddScoped<BCDAL.BaseRepository<App_ScheduledTask>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_Action>>();
builder.Services.AddScoped<BaseRepository<APP_UserPerSchool>>();
builder.Services.AddScoped<BaseRepository<APP_UsersPerSchedueledTask>>();
builder.Services.AddScoped<BCDAL.BaseRepository<APP_BuildingCurriculumCourseTimes>>();
builder.Services.AddScoped<BCDAL.BaseRepository<App_RegistrantRestrictions>>();
builder.Services.AddScoped<BCDAL.BaseRepository<App_RegistrantCities>>();
builder.Services.AddScoped<BCDAL.BaseRepository<App_RegistrantDocuments>>();
builder.Services.AddScoped<BCDAL.BaseRepository<AAA_Flight>>();
builder.Services.AddScoped<BCDAL.BaseRepository<AAAPackage>>();










builder.Services.AddScoped<TimeService>();

//builder.Services.AddAutoMapper(typeof(mapping));
builder.Services.AddScoped<BCDAL.BaseRepository<APP_RestrictionsCode>>();
builder.Services.AddScoped<RestrictionsCodeService>();
builder.Services.AddDbContext<BCDAL.DataContext>();
var app = builder.Build();
//app.UseRequestLoggingMiddleware();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("corsapp");
//app.UseCors(x => x
//    .AllowAnyOrigin()
//    .AllowAnyMethod()
//    .AllowAniHeader());
app.UseHttpsRedirection();
app.UseDeveloperExceptionPage();
app.UseAuthorization();

app.MapControllers();



app.Run();

//??****//@@@@@!!!!!
