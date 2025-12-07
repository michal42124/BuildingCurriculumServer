namespace BuildingCurriculum.DTO
{
	public class AAAFlightModel
	{


		public int IdFlight { get; set; }

		public string? NameFlight { get; set; }
		public int? MaxWeight { get; set; }

		public List<AAAPackageModel>? packages { get; set; } = new();

	}
}
