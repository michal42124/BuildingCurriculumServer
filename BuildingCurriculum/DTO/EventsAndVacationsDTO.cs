using BCDB;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class EventsAndVacationsDTO
    {
      
        public int? SchoolID { get; set; }
        public string? EventName { get; set; }
        public short? EventType { get; set; }
        public DateTime? HebrewDate { get; set; }
        public DateTime? GregorianDate { get; set; }
        public int? SemesterID { get; set; }
        public int? CourseID { get; set; }
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}
