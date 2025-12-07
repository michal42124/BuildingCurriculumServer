using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDAL
{
    public class DataContext : DbContext
    {
        protected readonly IConfiguration _configuration;

        public DataContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // חיבור ל-SQL Server עם הוספת ניסיון מחדש על שגיאות חולפות
            options.UseSqlServer(
                _configuration.GetConnectionString("sqlConnectionString"),
                sqlServerOptionsAction: sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 10,// מספר ניסיונות מקסימלי
                        maxRetryDelay: TimeSpan.FromSeconds(10), // מקסימום זמן עיכוב בין ניסיונות
                        errorNumbersToAdd: null // שגיאות SQL נוספות שיש לחזור עליהן
                    );
                });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<T_LearningStyle>().ToTable("T_LearningStyle");
        }

        // הכנסת הגדרת הטבלאות
        public DbSet<APP_BuildingCurriculumTime> APP_BuildingCurriculumTime { get; set; }
        public DbSet<APP_Location> APP_Location { get; set; }
        public DbSet<APP_BuildingCurriculumDay> APP_BuildingCurriculumDay { get; set; }
        public DbSet<APP_BuildingCurriculumStudent> APP_BuildingCurriculumStudent { get; set; }
        public DbSet<APP_BuildingCurriculumCourse> APP_BuildingCurriculumCourse { get; set; }
        public DbSet<APP_Course> APP_Course { get; set; }
        public DbSet<APP_BuildingCurriculumRestrictions> APP_BuildingCurriculumRestrictions { get; set; }
        public DbSet<APP_BuildingCurriculum> APP_BuildingCurriculum { get; set; }
        public DbSet<APP_DraftBuildingCurriculumStudent> APP_DraftBuildingCurriculumStudent { get; set; }
        public DbSet<APP_BuildingCurriculumContents> APP_BuildingCurriculumContents { get; set; }
        public DbSet<APP_BuildingCurriculumPurposeStudies> APP_BuildingCurriculumPurposeStudies { get; set; }
        public DbSet<APP_BuildingCurriculumTypeLearn> APP_BuildingCurriculumTypeLearn { get; set; }
        public DbSet<T_Field> T_Field { get; set; }
        public DbSet<T_CourseField> T_CourseField { get; set; }
        public DbSet<T_RestrictionType> T_RestrictionType { get; set; }
        public DbSet<APP_GroupSemesterPerCourse> APP_GroupSemesterPerCourse { get; set; }
        public DbSet<APP_Profession> APP_Profession { get; set; }
        public DbSet<APP_CourseConditionRestriction> APP_CourseConditionRestriction { get; set; }
        public DbSet<APP_CourseRestrictions> APP_CourseRestrictions { get; set; }
        public DbSet<APP_MeetingTimes> APP_MeetingTimes { get; set; }
        public DbSet<APP_Template> APP_Template { get; set; }
        public DbSet<APP_Address> APP_Address { get; set; }
        public DbSet<TAB_Street> TAB_Street { get; set; }
        public DbSet<TAB_City> TAB_City { get; set; }
        public DbSet<APP_EventsAndVacations> APP_EventsAndVacations { get; set; }
        public DbSet<T_EventsType> T_EventsType { get; set; }
        public DbSet<APP_TypesOfTime> APP_TypesOfTime { get; set; }
        public DbSet<APP_GeneralRestrictions> APP_GeneralRestrictions { get; set; }
        public DbSet<APP_LimitationCourses> APP_LimitationCourses { get; set; }
        public DbSet<APP_Mail> APP_Mail { get; set; }
        public DbSet<APP_MailDocument> APP_MailDocument { get; set; }
        public DbSet<APP_MailCoursePerGroup> APP_MailCoursePerGroup { get; set; }
        public DbSet<SEC_Role> SEC_Role { get; set; }
        public DbSet<SEC_UserRole> SEC_UserRole { get; set; }
        public DbSet<T_Days> T_Days { get; set; }
        public DbSet<APP_RestrictionsCode> APP_RestrictionsCode { get; set; }
        public DbSet<TAB_PurposeStudies> TAB_PurposeStudies { get; set; }
        public DbSet<T_LearningStyle> T_LearningStyle { get; set; }
        public DbSet<Tab_LearningContents> TAB_LearningContents { get; set; }
        public DbSet<App_ScheduledTask> App_ScheduledTask { get; set; }
        public DbSet<APP_Action> APP_Action { get; set; }
        public DbSet<TAB_ActionType> TAB_ActionType { get; set; }
        public DbSet<APP_Event> APP_Event { get; set; }
        public DbSet<APP_UserPerSchool> APP_UserPerSchool { get; set; }
        public DbSet<APP_UserPerYearbook> APP_UserPerYearbook { get; set; }
        public DbSet<APP_UsersPerSchedueledTask> APP_UsersPerSchedueledTasks { get; set; }
        public DbSet<APP_BuildingCurriculumCourseTimes> APP_BuildingCurriculumCourseTimes { get; set; }

		public DbSet<App_RegistrantRestrictions> App_RegistrantRestrictions { get; set; }
		public DbSet<App_RegistrantCities> App_RegistrantCities { get; set; }
		public DbSet<App_RegistrantDocuments> App_RegistrantDocuments { get; set; }
		public DbSet<AAAPackage> AAAPackages { get; set; }
		public DbSet<AAA_Flight> AAA_Flights { get; set; }







	}

}
