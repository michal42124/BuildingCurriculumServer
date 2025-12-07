using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumRestrictions", Schema = "Curr")]
    public class APP_BuildingCurriculumRestrictions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumRestrictionsID { get; set; }
        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set; }
        public float? Min { get; set; }
        public float? Max { get; set; }
        public bool? Required { get; set; }
        public short? Percentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Bigger_than { get; set; }
        public int? Smaller_than { get; set; }
        public int? Equal { get; set; }
        public short? FieldID { get; set; }
    }
}
