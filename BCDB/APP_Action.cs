using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Action
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdAction { get; set; }
        public string ActionName { get; set; }// – שם הפעולה
        [ForeignKey("IdActionType")]
        public int ActionTypeId { get; set; }// – מקושר לטבלת סוגי פעולות - Tab_taskType
        [NotMapped]
        public eActionType ActionType { get; set; }
        public string? FromDisplayName { get; set; }// השם שיוצג על המייל- 
        public string? CcList { get; set; }//רשימת מיילים שיצורפו למייל בעותק מופרדים בנקודה פסיק 
        public string? BccList { get; set; }//רשימת מיילים שיצורפו למייל בעותק מוסתר מופרדים בנקודה פסיק 
        public string? MailSubject { get; set; }//כותרת המייל - 
        public string? MailBody { get; set; }// - גוף המייל - ישמר בצורת טקסט HTML
        public string? ClosedAttachment { get; set; }//- מסמך סגור לצירוף, כתובת המיקום של המסמך באזור
        public string? ClosedPrivateAttachment { get; set; }//- מסמך סגור אישי לצירוף - כאן ישמר שם המסמך
        public int? OpenPrivateAttachment { get; set; } //- מסמך פתוח אישי - קישור לטבלת מסמכים פתוחים?
        public int SchoolId { get; set; }
        public int? YearbookId { get; set; }
        public int? UserCreated { get; set; }
        public int? UserUpdated { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }

    }
}
