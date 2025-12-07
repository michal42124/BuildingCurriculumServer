using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumPurposeStudies", Schema = "Curr")]
    public class APP_BuildingCurriculumPurposeStudies
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int BuildingCurriculumPurposeStudiesID {get; set;} 

        [ForeignKey("BuildingCurriculumID")]
        public int? BuildingCurriculumID { get; set;}
		public float? MinPurposePercent { get; set; }
		public float? MinPurposeHour{ get; set; }

        [ForeignKey("TAB_PurposeStudies")]
        public int? IdPurposeLearn { get; set; }
        public TAB_PurposeStudies? TAB_PurposeStudies { get; set; }


        public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
	}
}
