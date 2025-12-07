using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("T_RestrictionType", Schema = "Curr")]
    public class T_RestrictionType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RestrictionTypeID { get; set; }
        public string RestrictionTypeDes { get; set; }
        public int Code { get; set; }

    }
}
