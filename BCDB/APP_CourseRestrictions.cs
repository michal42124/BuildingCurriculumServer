using BCDB;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_CourseRestrictions", Schema = "Curr")]
    public class APP_CourseRestrictions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseRestrictionsID { get; set; }
		public int SchoolID { get; set; }
		public List<APP_LimitationCourses>? APP_LimitationCourses { get; set; }


		//this is some content to mess with

		public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }
    }
}