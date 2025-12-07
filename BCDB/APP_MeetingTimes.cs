using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_MeetingTimes", Schema = "Curr")]
    public class APP_MeetingTimes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MeetingTimesID { get; set; }
        public int? GroupSemesterPerCourseID { get; set; }
        [ForeignKey("IDGroupSemesterPerCourse")]
        public short MeetingDay { get; set; }
        public string? FromHour { get; set; }
        public string? ToHour { get; set; }
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreate { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}
