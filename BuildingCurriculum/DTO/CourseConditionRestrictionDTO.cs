using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class CourseConditionRestrictionDTO
    {
        public int CourseRestrictionsID { get; set; }
        public int Course1 { get; set; }
        public int Course2 { get; set; }
        public int schoolID { get; set; }
        public short conditionID { get; set; }
        public short CourseFieldID { get; set; }
    }

}
