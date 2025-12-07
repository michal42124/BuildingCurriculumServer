using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class SEC_UserRole
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserRoleId { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        [ForeignKey ("RoleId")]
        public int RoleId { get; set; }
        public int InstitutionCode { get; set; }//קוד מוסד
    }
}
