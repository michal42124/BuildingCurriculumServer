namespace BuildingCurriculum.DTO
{
    public class AddressDTO
    {
		public int IDAddress { get; set; }
		public int? CityID { get; set; }
		public int? StreetID { get; set; }
		public string? HouseNumber { get; set; }
		public string? ApartmentNumber { get; set; }
		public int? PoBox { get; set; }
		public int? ZipCode { get; set; }
		public int? neighborhoodID { get; set; }
		public string? Comment { get; set; }


	}
}
