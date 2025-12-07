using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_RestrictionsCode
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public int RestCodeID { get; set; } 
      public int schoolID { get; set; }
      public string CodeId1 { get; set; }
      public string conditionID { get; set;}
      public string CodeId2 { get; set;}
    }

}
