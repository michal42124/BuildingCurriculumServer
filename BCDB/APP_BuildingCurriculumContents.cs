using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumContents", Schema = "Curr")]
    public class APP_BuildingCurriculumContents
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumContentsID { get; set; }
        public int? ContentsNum { get; set; }
      //  public int CurriculumNum { get; set; }

        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set; }
        public float? MinimumContentPercentage { get; set; }
        public float? MinimumContentHours { get; set; }

        [ForeignKey("TAB_LearningContents")]
        public int? IdLearningContents { get; set; }
        public Tab_LearningContents TAB_LearningContents { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}
