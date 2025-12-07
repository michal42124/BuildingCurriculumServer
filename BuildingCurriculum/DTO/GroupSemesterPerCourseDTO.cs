using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class GroupSemesterPerCourseDTO
    {
        public int IDGroupSemesterPerCourse { get; set; }
        public int? SemesterID { get; set; }
        public int? CourseID { get; set; }
        public CourseDTO? APP_Course { get; set; }
        public int? GroupID { get; set; }
        public string? Code { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        //FK
        public bool? ConditionalOnTheNumberOfRegistrants { get; set; }
        public int? Location { get; set; }
        public short? MaximumRegistrantsForTheCourse { get; set; }
        public string? MeetingName { get; set; }
        public short? MinimumRegistrantsRequired { get; set; }
        public short? NumberOfMeetings { get; set; }
        public string? Color { get; set; }
    }
}
