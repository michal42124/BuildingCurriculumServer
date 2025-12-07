using BCDB;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingCurriculum.DTO
{
	public class AAAPackageModel
	{

		public int IdPackage { get; set; }

		public string? NamePackage { get; set; }

		public int? Weight { get; set; }

		public int? FlightID { get; set; }
		
	}
}
