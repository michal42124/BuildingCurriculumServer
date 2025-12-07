using BCDB;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
    public class ScheduledTaskDTO
    {
        public int IdScheduledTask { get; set; }
        public DateTime TaskTime { get; set; }// – שעת ותאריך הפעולה
        public int? EventId { get; set; }// – מקושר לטבלת אירוע- App_event, לפי שדה זה נדע עבור מי להפעיל את הפעולה
        public EventDTO? Event { get; set; }
        public bool? wasDone { get; set; }// – האם הפעולה בוצעה כבר
        public string? LogStatus { get; set; }// - לוג לססטוס הפעולה - המיקום של קובץ הלוג באזור
        public int? ActionId { get; set; }// – מקושר לטבלת פעולות - App_task
        public ActionDTO? Action { get; set; }
    }
}