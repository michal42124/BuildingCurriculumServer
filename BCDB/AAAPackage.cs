using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class AAAPackage
	{

		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdPackage { get; set; }

		public string NamePackage { get; set; }

		public int Weight { get; set; }
		
		//public DateTime Date { get; set; }

		[ForeignKey("AAA_Flight")]
		public int? FlightID { get; set; }
		public AAA_Flight Flight { get; set; }


	}
}
