using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumTypeLearn", Schema = "Curr")]
    public class APP_BuildingCurriculumTypeLearn
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumTypeLearnID { get; set; }
        //public int TypeLearnID { get; set; }
        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set; }
        public float? TypeLearnPercent { get; set; }

        [ForeignKey("T_LearningStyle")]
        public int? IdLearningStyle { get; set; }
        public T_LearningStyle? T_LearningStyle { get; set; }

        //[ForeignKey("TAB_PurposeStudies")]
        //public int? IdLearningStyle { get; set; }
        //public T_Lear? TAB_PurposeStudies { get; set; }

        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}
