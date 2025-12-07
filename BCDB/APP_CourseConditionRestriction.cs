using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_CourseConditionRestriction", Schema = "Curr")]
    public class APP_CourseConditionRestriction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseRestrictionsID { get; set; }
        public int Course1 { get; set; }
        public int Course2 { get; set; }
        public int schoolID { get; set; }
        public short conditionID { get; set; }
        public short? CourseFieldID { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? UserCreated { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UserUpdate { get; set; }

    }
}
