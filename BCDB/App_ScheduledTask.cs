using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class App_ScheduledTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdScheduledTask { get; set; }
        public DateTime TaskTime { get; set; }// – שעת ותאריך הפעולה
        [ForeignKey("IdEvent")]
        public int? EventId { get; set; }// – מקושר לטבלת אירוע- App_event, לפי שדה זה נדע עבור מי להפעיל את הפעולה
        public APP_Event? Event { get; set; }
        public bool? wasDone { get; set; }// – האם הפעולה בוצעה כבר
        public string? LogStatus { get; set; }// - לוג לססטוס הפעולה - המיקום של קובץ הלוג באזור
        [ForeignKey("IdAction")]
        public int? ActionId { get; set; }// – מקושר לטבלת פעולות - App_task
        public APP_Action? Action { get; set; }
    }
}
