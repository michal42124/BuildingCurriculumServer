namespace BuildingCurriculum.DTO
{
    public class EventDTO
    {
        public int IdEvent { get; set; }
        public string EventName { get; set; }// – שם האירוע
        public int EventTypeId { get; set; }// – מקושר לטבלת סוג ארוע Tab_EventType
        public DateTime EventTimeFrom { get; set; }// – שעת ותאריך תחילת האירוע
        public DateTime EventTimeTo { get; set; }// – שעת ותאריך סוף האירוע
        public int SchoolId { get; set; }
    }
}
