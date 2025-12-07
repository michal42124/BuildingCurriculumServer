using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class RegistrantRestrictionsDTO
	{
		public int? BuildingCurriculumId { get; set; }
		public bool? Man { get; set; }
		public bool? Woman { get; set; }
		public int? FromAge { get; set; }
		public int? ToAge { get; set; }
	}
}
