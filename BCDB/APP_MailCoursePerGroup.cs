using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class APP_MailCoursePerGroup
	{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MailCoursePerGroupID { get; set; }

		[ForeignKey("MailID")]
		public int MailID { get; set; }
		[ForeignKey("GroupSemesterPerCourseID")]
		public int GroupSemesterPerCourseID { get; set; }

		public APP_Mail App_Mail { get; set; }
		public APP_GroupSemesterPerCourse App_GroupSemesterPerCourse { get; set; }


		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }


	}
}
