using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_EventsAndVacations", Schema = "Curr")]

    public class APP_EventsAndVacations
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EventsAndVacationsID { get; set; }
        //FK - there is not School table to do the fk
        public int? SchoolID { get; set; }
        public string? EventName { get; set; }
        public short? EventType { get; set; }
        public DateTime? HebrewDate { get; set; }
        public DateTime? GregorianDate { get; set; }
        [ForeignKey("IDSemester")]
        public int? IDSemester { get; set; }
        [ForeignKey("IDCourse")]
        public int? IDCourse { get; set; }
        //FK -  there is not UserCreated table to do the fk
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}
