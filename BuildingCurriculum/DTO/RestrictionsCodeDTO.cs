using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class RestrictionsCodeDTO
    {
        [Required]
        public int RestCodeID { get; set; }

        [Required]
        public int schoolID { get; set; }
        [Required]
        public string CodeId1 { get; set; }
        [Required]
        public string conditionID { get; set; }
        [Required]
        public string CodeId2 { get; set; }
       
    }
}
