using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class ProfessionDTO
    {
        public string Name { get; set; }
        public int? CoordinatorID { get; set; }
        public int? SchoolID { get; set; }
        public int? ProfessionCategoryID { get; set; }
        public bool? IsActive { get; set; }
        public int? UniqueCodeID { get; set; }
        public int? CoordinationTypeId { get; set; }
    }
}
