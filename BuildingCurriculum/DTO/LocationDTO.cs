using BCDB;

namespace BuildingCurriculum.DTO
{
    public class LocationDTO
    {
        public int IDLocation { get; set; }
        public string? NameLocation { get; set; }
        public string? Building { get; set; }
        public string? Floor { get; set; }
        public string? Wing { get; set; }
        public int AddressID { get; set; }
        public AddressDTO? Address { get; set; }

    }
}
