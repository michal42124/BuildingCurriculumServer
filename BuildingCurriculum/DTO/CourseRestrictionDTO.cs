using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class CourseRestrictionDTO
    {
       
      
        public int? schoolID { get; set; }
		public List<LimitationCoursesDTO>? APP_LimitationCourses { get; set; }


	}
}

