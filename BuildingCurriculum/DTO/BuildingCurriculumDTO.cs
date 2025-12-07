using BCDB;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class BuildingCurriculumDTO
	{
		public int BuildingCurriculumID { get; set; }
		public int? LocationID { get; set; }
		public int? SchoolID { get; set; }
		public string? BuildingCurriculumName { get; set; }
		public float? Payment { get; set; }
		public float? SumDiscount { get; set; }
		public float? PercentageDiscount { get; set; }
		public int? RoomID { get; set; }
		public float? MinPrice { get; set; }
		public float? MaxPrice { get; set; }
		public float? MinHours { get; set; }
		public float? MaxHours { get; set; }
		public LocationDTO? Location { get; set; }
		public List<BuildingCurriculumDayDTO>? APP_BuildingCurriculumDays { get; set; }
		public List<BuildingCurriculumTimeDTO>? APP_BuildingCurriculumTimes { get; set; }
		public List<BuildingCurriculumContentsDTO>? APP_BuildingCurriculumContents { get; set; }
        public List<BuildingCurriculumTypeLearnDTO>? APP_BuildingCurriculumTypeLearn { get; set; }
        public List<BuildingCurriculumPurposeStudiesDTO>? APP_BuildingCurriculumPurposeStudies { get; set; }


	
		
	
		
		
	}
}
