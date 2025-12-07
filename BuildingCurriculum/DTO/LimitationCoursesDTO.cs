using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class LimitationCoursesDTO
	{
		[ForeignKey("CourseRestrictionsID")]
		public int? CourseRestrictionsID { get; set; }
		public int? Course1 { get; set; }
		public int? Course2 { get; set; }
		public int? ConditionID { get; set; }




	}
}
