using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class RegistrantCitiesService
	{
		private readonly BaseRepository<App_RegistrantCities> _registrantCities;
		public RegistrantCitiesService(BaseRepository<App_RegistrantCities> registrantCities)
		{
			_registrantCities = registrantCities;
		}

		public async Task<List<App_RegistrantCities>> AddRegistrantCities(List<App_RegistrantCities> appRegisrantCities)
		{
			List<App_RegistrantCities> result = _registrantCities.AddOrUpdateList(appRegisrantCities);
			await _registrantCities.SaveChangesAsync();
			return result;
		}
	}
}
