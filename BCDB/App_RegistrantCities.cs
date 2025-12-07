using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
	[Table("App_RegistrantCities", Schema = "Curr")]
	public class App_RegistrantCities
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int App_RegisrantCitiesID { get; set; }
		public int? CityId { get; set; }

		[ForeignKey("BuildingCurriculumID")]
		public int? BuildingCurriculumId { get; set; }
		public DateTime? InsertDate { get; set; }
		public int? UserCreated { get; set; }
		public DateTime? UpdateDate { get; set; }
		public int? UserUpdate { get; set; }



	}

}
