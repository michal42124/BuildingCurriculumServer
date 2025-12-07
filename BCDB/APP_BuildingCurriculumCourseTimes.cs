using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_BuildingCurriculumCourseTimes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBuildingCurriculumCourseTimes { get; set; }
        //GroupSemesterPerCoursId -מקושר לטבלת groupSemester…
        [ForeignKey("APP_GroupSemesterPerCourse")]
        public int? GroupSemesterPerCoursId { get; set; }
        public APP_GroupSemesterPerCourse? APP_GroupSemesterPerCourse { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        [ForeignKey("T_Days")]
        public int? DayId { get; set; }
        public T_Days? T_Days { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}
