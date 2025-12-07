using BCDB;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class MeetingTimesDTO
    {
        public int GroupSemesterPerCourseID { get; set; }
        public short MeetingDay { get; set; }
        public string FromHour { get; set; }
        public string ToHour { get; set; }
    }
}
