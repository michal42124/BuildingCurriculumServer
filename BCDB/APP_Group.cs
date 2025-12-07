using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDGroup { get; set; }
        //FK
        public int? AgeGroupID { get; set; }
        //FK
        public int? SchoolID { get; set; }
        //FK
        public int? TypeGroupID { get; set; }
        public int? ExtensionID { get; set; }
        //FK
        public int? VoiceSpaceID { get; set; }

        //FK
        public int? ListeningTimeID { get; set; }
        //FK
        public int? UserCreatedID { get; set; }

        public DateTime? DateCreated { get; set; }

        //FK
        public int? UserUpdatedID { get; set; }

        public DateTime? DateUpdated { get; set; }
        public string? NameGroup { get; set; }
        //FK
        public int? CoordinationTypeID { get; set; }
    }
}
