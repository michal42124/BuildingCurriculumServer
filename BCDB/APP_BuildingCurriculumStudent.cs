using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BCDB
{
    [Table("APP_BuildingCurriculumStudent", Schema = "Curr")]
    public class APP_BuildingCurriculumStudent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumStudentId { get; set; }

        [ForeignKey("App_buildingCurriculum")]
        public int? BuildingCurriculumID { get; set; }

        public int StudentId { get; set; }

        [ForeignKey("GroupSemesterPerCourse")]
        public int? GroupSemesterPerCourseID { get; set; }

        [ForeignKey("BuildingCurriculumTimes")]
        public int? TimeId { get; set; }

        [ForeignKey("BuildingCurriculumDay")]
        public int? DayId { get; set; }

        public DateTime? DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }
    }
}