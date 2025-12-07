using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class BuildingCurriculumContentsDTO
	{
		public int BuildingCurriculumContentsID { get; set; }
		public int? ContentsNum { get; set; }
		public int? BuildingCurriculumID { get; set; }
        public float? MinimumContentPercentage { get; set; }
        public float? MinimumContentHours { get; set; }
		public int? IdLearningContents { get; set; }

	}
}
