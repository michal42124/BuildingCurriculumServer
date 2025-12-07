using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class TAB_ActionType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdActionType { get; set; }
        public string ActionTypeName { get; set; }// – שם סוג הפעולה(שליחת מייל / הודעה קולית / מרחב קולי / העלאת הודעה)

    }
}
