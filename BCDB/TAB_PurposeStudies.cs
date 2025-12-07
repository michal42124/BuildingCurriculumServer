using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class TAB_PurposeStudies
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IdPurposeStudies { get; set; }
        public string? PurposeStudiesName { get; set; }
        public int? schoolId { get; set; }
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdated { get; set; }

    }
}
