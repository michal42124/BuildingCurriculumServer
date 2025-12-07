using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_GroupSemesterPerCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDGroupSemesterPerCourse { get; set; }
        [ForeignKey("IDSemester")]
        public int? SemesterID { get; set; }
        [ForeignKey("APP_Course")]
        public int? CourseID { get; set; }
        public APP_Course? APP_Course { get; set; }
        [ForeignKey("IDGroup")]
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
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}
