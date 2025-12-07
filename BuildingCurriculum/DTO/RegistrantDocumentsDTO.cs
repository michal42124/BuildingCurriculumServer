using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class RegistrantDocumentsDTO
	{
		public int? BuildingCurriculumId { get; set; }
		public string? DocName { get; set; }
		public int? DocTypeId { get; set; }
	}
}
