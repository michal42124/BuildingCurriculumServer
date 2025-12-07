using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{

	public class APP_MailDocument
	{

		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int MailDocumentID { get; set; }
		public int DocumentID { get; set; }

		[ForeignKey("MailID")]
		public int MailID { get; set; }

		public APP_Mail App_Mail { get; set; }
		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
	}
}
