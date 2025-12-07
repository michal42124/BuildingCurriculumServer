using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Semester
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDSemester { get; set; }
        public string? Name { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? Todate { get; set; }
        //FK
        public int? YearBooKID { get; set; }
        //FK
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreated { get; set; }
        //FK
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdated { get; set; }
        //FK
        public int? CoordinationTypeID { get; set; }
    }
}
