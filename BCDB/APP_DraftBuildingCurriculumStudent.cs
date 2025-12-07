using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_DraftBuildingCurriculumStudent", Schema = "Curr")]
    public class APP_DraftBuildingCurriculumStudent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DraftBuildingCurriculumStudentId { get; set; }
        public int StudentID { get; set; }
        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set; }
        [ForeignKey("IDGroupSemesterPerCourse")]
        public int GroupSemesterPerCourseID { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}
