using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class LocationService
	{

		private readonly BaseRepository<APP_Location> _aPP_Location;

		public LocationService(BaseRepository<APP_Location> aPP_Location)
		{
			_aPP_Location = aPP_Location;
		}

		public async Task<APP_Location> AddLocation(APP_Location aPP_Location)
		{
			
			EntityEntry<APP_Location> result = _aPP_Location.Add(aPP_Location);
			await _aPP_Location.SaveChangesAsync();
			return result.Entity;
		}

		public async Task<APP_Location> GetLocationByID(int locationID)
		{
			return await _aPP_Location.Items.FindAsync(locationID);
		}

		public async Task<List<APP_Location>> GetLocation()
		{
			var result = await _aPP_Location.Items.ToListAsync();
			return result;
		}
	}
}
