using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Profession
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDProfession { get; set; }
        public string Name { get; set; }
        public int? CoordinatorID { get; set; }
        public int? SchoolID { get; set; }
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreate { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
        public int? ProfessionCategoryID { get; set; }
        public bool? IsActive { get; set; }
        public int? UniqueCodeID { get; set; }
        public int? CoordinationTypeId { get; set; }
       
    }
}
