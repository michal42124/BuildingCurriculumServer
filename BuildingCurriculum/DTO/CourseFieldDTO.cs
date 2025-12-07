using BCDB;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
    public class CourseFieldDTO
    {
        public short CourseFieldID { get; set; }
        public string CourseFieldDes { get; set; }
        public string TableName { get; set; }

        public int RestrictionTypeId { get; set; }

    }
}
