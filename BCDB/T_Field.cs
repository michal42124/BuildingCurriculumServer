using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("T_Field", Schema = "Curr")]
    public class T_Field
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public short FieldID { get; set; }
        public string FieldName { get; set; }
        public int Table { get; set; }
        public int? Type { get; set; }
        
    }
}
