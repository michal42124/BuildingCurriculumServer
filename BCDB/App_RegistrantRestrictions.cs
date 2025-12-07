using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	[Table("App_RegistrantRestrictions", Schema = "Curr")]
	public class App_RegistrantRestrictions
	{


		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int RegistrantRestrictionsID{ get; set; }

		[ForeignKey("BuildingCurriculumID")]
		public int? BuildingCurriculumId { get; set; }
		public bool? Man { get; set; }
		public bool? Woman { get; set; }
		public int? FromAge { get; set; }
		public int? ToAge { get; set; }
		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }








	}
}
