using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BCDB
{
    [Table("APP_BuildingCurriculumTime", Schema = "Curr")]
    public class APP_BuildingCurriculumTime
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumTimeID { get; set; }

        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set; }
        public APP_BuildingCurriculum BuildingCurriculum { get; set; }

        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}