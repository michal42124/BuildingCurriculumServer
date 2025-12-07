using BCDB;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class TaskSchedulingDTO
    {
        public int TaskSchedulingId { get; set; }
        public DateTime ShippingDate { get; set; }
        public short? beforeORafter { get; set; }
        public int? eventID { get; set; }
        public int? TimeTypeID { get; set; }

        public short? amountOfTime { get; set; }
    }
}
