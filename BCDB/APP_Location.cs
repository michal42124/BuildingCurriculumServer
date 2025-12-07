using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_Location", Schema = "Curr")]
    public class APP_Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDLocation { get; set; }
        public string? NameLocation { get; set; }
        public string? Building { get; set; }
        public string? Floor { get; set; }
        public string? Wing { get; set; }
        public int? AddressID { get; set; }
        public APP_Address? APP_Address { get; set; }

    }
}
