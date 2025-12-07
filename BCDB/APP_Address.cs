using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Address
    {
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IDAddress { get; set; }
		public int? CityID { get; set; }
		public int? StreetID { get; set; }
		public string? HouseNumber { get; set; }
		public string? ApartmentNumber { get; set; }
		public int? PoBox { get; set; }
		public int? ZipCode { get; set; }
		public int? NeighborhoodID { get; set; }
		public int? UserCreatedID { get; set; }
		public DateTime? DateCreated { get; set; }
		public int? UserUpdatedID { get; set; }
		public DateTime? DateUpdated { get; set; }
		public string? Comment { get; set; }



	}
}
