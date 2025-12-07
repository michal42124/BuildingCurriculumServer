using BCDB;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class BuildingCurriculumCourseTimesDTO
    {
        public int IDBuildingCurriculumCourseTimes { get; set; }
        public GroupSemesterPerCourseDTO? APP_GroupSemesterPerCourse { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DaysDTO? T_Days { get; set; }
    }
}
