using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	public class AAA_Flight
	{

		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdFlight { get; set; }

		public string NameFlight { get; set; }
		public int MaxWeight { get; set; }

		public List<AAAPackage> packages { get; set; } = new();

	}
}
