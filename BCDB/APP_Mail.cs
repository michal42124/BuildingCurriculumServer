using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class APP_Mail
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int MailID { get; set; }
		public string? MailDescription { get; set; }
		public string? Subject { get; set; }
		public string? MessageBody { get; set; }
		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }
	}
}
