using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumDay", Schema = "Curr")]
    public class APP_BuildingCurriculumDay
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingCurriculumDayID { get; set; }

		[ForeignKey("BuildingCurriculumID")]

		public int? BuildingCurriculumID { get; set; }

        [ForeignKey("T_Days")]
        public int? DayId { get; set; }
        public T_Days? T_Days { get; set; }
        //את השדות האלו אמרו לנו לא לשים בDTO
        //מעניין, חשבתי שהוא לא יכול להמיר אם חסר לו שדות
        //ומה עם 2 אלה?T_Days BuildingCurriculumDayID
        //T_Days
        //הוא רק אוביקט של navigatioon גם בפרויקט הקודם לא שמתי אותו בDTO ועבד מעולה
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }


    }
}
