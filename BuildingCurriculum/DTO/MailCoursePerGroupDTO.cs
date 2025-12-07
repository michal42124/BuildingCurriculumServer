using BCDB;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class MailCoursePerGroupDTO
	{


		public int MailCoursePerGroupID { get; set; }

		public int MailID { get; set; }
		public int GroupSemesterPerCourseID { get; set; }

		public MailDTO App_Mail { get; set; }
		public GroupSemesterPerCourseDTO App_GroupSemesterPerCourse { get; set; }


	}
}
