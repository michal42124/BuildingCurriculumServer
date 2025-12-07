using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	[Table("App_RegistrantDocuments", Schema = "Curr")]
	public class App_RegistrantDocuments
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int RegistrantDocumentsID { get; set; }
		[ForeignKey("BuildingCurriculumID")]
		public int? BuildingCurriculumId { get; set; }
		public string? DocName { get; set; }
		public int? DocTypeId { get; set; }

		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }

	}
}
