using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class APP_LimitationCourses
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int LimitationCoursesID { get; set; }

		[ForeignKey("CourseRestrictionsID")]
		public int CourseRestrictionsID { get; set; }
		public int Course1 { get; set; }
		public int Course2 { get; set; }
		public int ConditionID { get; set; }

		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
	}
}
