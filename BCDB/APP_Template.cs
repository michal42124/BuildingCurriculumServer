using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_Template", Schema = "Curr")]

    public class APP_Template
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocumentTemplateID { get; set; }
        public int SchoolID { get; set; }
        public short TemplateNum { get; set; }
        public string TemplateName { get; set; }
        public string FillCode { get; set; }
        public byte[] Template { get; set; }
        public DateTime InsertDate { get; set; }
        public int UserCreated { get; set; }
        public DateTime UpdateDate { get; set; }
        public int UserUpdate { get; set; }

    }

}
