using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("T_CourseField", Schema = "Curr")]
    public class T_CourseField
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public short CourseFieldID { get; set; }
        public string CourseFieldDes { get; set; }
        public string? TableName { get; set; }

        [ForeignKey("RestrictionTypeID")]
        public int RestrictionTypeId { get; set; }

       
    }
}
