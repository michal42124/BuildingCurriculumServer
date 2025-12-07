using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class BuildingCurriculumCourseDTO
    {
        [Required]
        public int? BuildingCurriculumID { get; set; }
        [Required]
        public int? CourseID { get; set; }
    }
}
