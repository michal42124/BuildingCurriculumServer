using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
    public class UserRoleDTO
    {
        public int UserRoleId { get; set; }

        public int UserId { get; set; }
 
        public int RoleId { get; set; }
        public int InstitutionCode { get; set; }//קוד מוסד
    }
}
