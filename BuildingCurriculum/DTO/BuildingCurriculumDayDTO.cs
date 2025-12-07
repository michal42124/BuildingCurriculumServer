using BCDB;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class BuildingCurriculumDayDTO
    {
        public int? BuildingCurriculumID { get; set; }
		public int? DayId { get; set; }
		public DaysDTO? T_Days { get; set; }
      

    }
}
