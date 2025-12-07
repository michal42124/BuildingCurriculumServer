using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculum", Schema = "Curr")]
    public class APP_BuildingCurriculum
	{
	

		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int BuildingCurriculumID { get; set; }
		[ForeignKey("IDLocation")]
		public int? LocationID { get; set; }
		public int? SchoolID { get; set; }
        public string? BuildingCurriculumName { get; set; }
		public float? Payment { get; set; }
		public float? SumDiscount { get; set; }
		public float? PercentageDiscount { get; set; }
		public int? RoomID { get; set; }
        public float? MinPrice { get; set; }
		public float? MaxPrice { get; set; }
		public float? MinHours { get; set; }
		public float? MaxHours { get; set; }
		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
		public APP_Location? Location { get; set; }
		
	}
}
