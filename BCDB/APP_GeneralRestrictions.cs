using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class APP_GeneralRestrictions
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int GeneralRestrictionsID { get; set; }
		public int SchoolID { get; set; }
		public float? MinPrice { get; set; }
		public float? MaxPrice { get; set; }
		public float? MinHours { get; set; }
		public float? MaxHours { get; set; }

		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
	}
}
